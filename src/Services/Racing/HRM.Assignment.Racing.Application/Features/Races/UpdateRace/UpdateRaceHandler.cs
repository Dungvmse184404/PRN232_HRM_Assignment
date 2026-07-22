using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Races.UpdateRace;

internal sealed class UpdateRaceHandler(
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateRaceCommand>
{
    public async Task<Result> Handle(UpdateRaceCommand command, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(command.RaceId));

        // Prevent editing race that is ongoing, finished, or cancelled
        if (race.Status is RaceStatus.Ongoing or RaceStatus.Finished or RaceStatus.Cancelled)
            return Result.Failure(new Error("Race.InvalidStatus", "Không thể sửa cuộc đua đang diễn ra, đã kết thúc hoặc đã hủy."));

        // Check time conflict trên cùng track (trừ chính race đang sửa).
        if (command.ScheduledStart != race.ScheduledStart || command.ScheduledEnd != race.ScheduledEnd)
        {
            var overlapping = await races.IsOverlappingAsync(
                race.TrackId, command.ScheduledStart, command.ScheduledEnd, command.RaceId, cancellationToken);
            if (overlapping)
                return Result.Failure(RaceErrors.TimeConflict);
        }

        race.UpdateDetails(
            command.Name.Trim(),
            command.ScheduledStart,
            command.ScheduledEnd,
            command.DistanceM,
            command.MaxHorses,
            command.RegistrationDeadline);

        // FR-10: đồng bộ danh sách vòng đua.
        // - RoundNumber có trong newRounds nhưng chưa có → thêm.
        // - RoundNumber đã có → update tên + scheduledTime.
        // - RoundNumber có trong race nhưng không có trong newRounds → xóa.
        if (command.Rounds is { Count: > 0 } || race.Rounds.Count > 0)
        {
            var newRounds = command.Rounds ?? Array.Empty<CreateRaceRoundItem>();

            // Check duplicate round numbers
            var duplicateRounds = newRounds
                .GroupBy(r => r.RoundNumber)
                .Any(g => g.Count() > 1);
            if (duplicateRounds)
                return Result.Failure(new Error("Race.DuplicateRounds", "Số thứ tự vòng đua không được trùng nhau."));

            var newByNumber = newRounds.ToDictionary(r => r.RoundNumber);
            var existingByNumber = race.Rounds.ToDictionary(r => r.RoundNumber);

            // Xóa rounds không còn trong newRounds
            foreach (var existing in existingByNumber.Values)
            {
                if (!newByNumber.ContainsKey(existing.RoundNumber))
                    race.RemoveRound(existing);
            }

            // Thêm mới / update
            foreach (var nr in newByNumber.Values)
            {
                if (existingByNumber.TryGetValue(nr.RoundNumber, out var existing))
                {
                    existing.UpdateDetails(
                        string.IsNullOrWhiteSpace(nr.Name) ? null : nr.Name.Trim(),
                        nr.ScheduledTime);
                }
                else
                {
                    race.AddRound(new RaceRound(
                        Guid.NewGuid(), race.Id, nr.RoundNumber,
                        string.IsNullOrWhiteSpace(nr.Name) ? null : nr.Name.Trim(),
                        nr.ScheduledTime));
                }
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
