using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Features.Races.CreateRace;

internal sealed class CreateRaceHandler(
    IRaceRepository races,
    ITrackRepository tracks,
    ITournamentRepository tournaments,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateRaceCommand, RaceDto>
{
    public async Task<Result<RaceDto>> Handle(CreateRaceCommand command, CancellationToken cancellationToken)
    {
        // 1. Check tournament exists
        var tournament = await tournaments.GetByIdAsync(command.TournamentId, cancellationToken);
        if (tournament is null)
            return Result.Failure<RaceDto>(TournamentErrors.NotFound(command.TournamentId));

        // 2. Check track exists
        var track = await tracks.GetByIdAsync(command.TrackId, cancellationToken);
        if (track is null)
            return Result.Failure<RaceDto>(RaceErrors.TrackNotFound);

        // 3. Check time conflict — same track within same time window (FR-10 TC02)
        var overlapping = await races.IsOverlappingAsync(command.TrackId, command.ScheduledStart, command.ScheduledEnd, null, cancellationToken);
        if (overlapping)
            return Result.Failure<RaceDto>(new Error("Race.TimeConflict", "Đã có cuộc đua trên đường đua này trong khung giờ này."));

        // 4. Check duplicate round numbers
        if (command.Rounds is { Count: > 0 })
        {
            var duplicateRounds = command.Rounds
                .GroupBy(r => r.RoundNumber)
                .Any(g => g.Count() > 1);
            if (duplicateRounds)
                return Result.Failure<RaceDto>(new Error("Race.DuplicateRounds", "Số thứ tự vòng đua không được trùng nhau."));
        }

        var race = Domain.Races.Race.Create(
            command.TournamentId,
            command.TrackId,
            command.Name.Trim(),
            command.ScheduledStart,
            command.ScheduledEnd,
            command.DistanceM,
            command.MaxHorses,
            command.RegistrationDeadline);

        if (command.Rounds is { Count: > 0 })
        {
            foreach (var r in command.Rounds.OrderBy(r => r.RoundNumber))
            {
                race.AddRound(new RaceRound(
                    Guid.NewGuid(), race.Id, r.RoundNumber,
                    string.IsNullOrWhiteSpace(r.Name) ? null : r.Name.Trim(),
                    r.ScheduledTime));
            }
        }

        races.Add(race);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // m6 fix: enrich TournamentName/TrackName trong response thay vì trả "".
        // tournament/track đã được fetch ở đầu handler để validate -> dùng lại.
        return new RaceDto(
            race.Id, race.TournamentId, tournament?.Name ?? "", race.TrackId, track?.Name ?? "",
            race.Name, race.ScheduledStart, race.ScheduledEnd, race.DistanceM, race.MaxHorses,
            0, race.RegistrationDeadline, (short)race.Status, race.Status.ToString(), race.CreatedAtUtc,
            race.Rounds.Select(RaceRoundDto.FromRound).ToArray());
    }
}
