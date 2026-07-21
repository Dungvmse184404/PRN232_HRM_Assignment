using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.ApproveEntry;

internal sealed class ApproveEntryHandler(
    IRaceEntryRepository entries,
    IUnitOfWork unitOfWork) : ICommandHandler<ApproveEntryCommand>
{
    public async Task<Result> Handle(ApproveEntryCommand command, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(command.EntryId, cancellationToken);
        if (entry is null)
            return Result.Failure(RaceEntryErrors.NotFound(command.EntryId));

        if (entry.Status != EntryStatus.Registered)
            return Result.Failure(RaceEntryErrors.WrongStatus);

        entry.ChangeStatus(EntryStatus.Approved);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
