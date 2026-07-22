using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.ConfirmHorseEntry;

internal sealed class ConfirmHorseEntryHandler(
    IRaceEntryRepository entries,
    IRaceRepository races,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<ConfirmHorseEntryCommand>
{
    public async Task<Result> Handle(ConfirmHorseEntryCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure(Error.Unauthorized("Cần đăng nhập để xác nhận."));

        var entry = await entries.GetByIdAsync(command.EntryId, cancellationToken);
        if (entry is null)
            return Result.Failure(RaceEntryErrors.NotFound(command.EntryId));

        if (entry.OwnerUserId != userId)
            return Result.Failure(RaceEntryErrors.NotOwner);

        if (entry.Status != EntryStatus.Approved)
            return Result.Failure(RaceEntryErrors.WrongStatus);

        // #3 fix: chặn confirm khi race đã Ongoing/Finished/Cancelled.
        // Trước đây không check -> owner confirm được entry của race đã kết thúc -> data inconsistent.
        var race = await races.GetByIdAsync(entry.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(entry.RaceId));

        if (race.Status is RaceStatus.Ongoing or RaceStatus.Finished or RaceStatus.Cancelled)
            return Result.Failure(RaceErrors.InvalidStatus(race.Status));

        entry.Confirm();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
