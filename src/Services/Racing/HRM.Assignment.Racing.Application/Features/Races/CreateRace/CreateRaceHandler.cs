using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Races.CreateRace;

internal sealed class CreateRaceHandler(
    IRaceRepository races,
    ITrackRepository tracks,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateRaceCommand, RaceDto>
{
    public async Task<Result<RaceDto>> Handle(CreateRaceCommand command, CancellationToken cancellationToken)
    {
        var track = await tracks.GetByIdAsync(command.TrackId, cancellationToken);
        if (track is null)
            return Result.Failure<RaceDto>(RaceErrors.TrackNotFound);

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
            foreach (var r in command.Rounds)
            {
                race.AddRound(new RaceRound(
                    Guid.NewGuid(), race.Id, r.RoundNumber,
                    string.IsNullOrWhiteSpace(r.Name) ? null : r.Name.Trim(),
                    r.ScheduledTime));
            }
        }

        races.Add(race);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Reload to get the rounds
        return await MapToDto(races, race.Id, cancellationToken);
    }

    internal static async Task<RaceDto> MapToDto(IRaceRepository races, Guid raceId, CancellationToken ct)
    {
        var r = (await races.GetByIdAsync(raceId, ct))!;
        return new RaceDto(
            r.Id, r.TournamentId, "", r.TrackId, "",
            r.Name, r.ScheduledStart, r.ScheduledEnd, r.DistanceM, r.MaxHorses,
            0, r.RegistrationDeadline, (short)r.Status, r.Status.ToString(), r.CreatedAtUtc,
            r.Rounds.Select(RaceRoundDto.FromRound).ToArray());
    }
}
