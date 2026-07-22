using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.ApproveEntry;

internal sealed class ApproveEntryHandler(
    IRaceEntryRepository entries,
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<ApproveEntryCommand>
{
    public async Task<Result> Handle(ApproveEntryCommand command, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(command.EntryId, cancellationToken);
        if (entry is null)
            return Result.Failure(RaceEntryErrors.NotFound(command.EntryId));

        if (entry.Status != EntryStatus.Registered)
            return Result.Failure(RaceEntryErrors.WrongStatus);

        // M2 fix: chặn duyệt entry khi race đã hết giai đoạn đăng ký.
        // Trước đây không check -> Admin approve được entry của race đã Finished/Cancelled.
        var race = await races.GetByIdAsync(entry.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(entry.RaceId));

        if (race.Status is not (RaceStatus.RegistrationOpen or RaceStatus.RegistrationClosed or RaceStatus.Scheduled))
            return Result.Failure(RaceErrors.InvalidStatus(race.Status));

        entry.ChangeStatus(EntryStatus.Approved);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
