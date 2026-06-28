using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.UpdateJockeyStatus;

internal sealed class UpdateJockeyStatusHandler(
    IJockeyRepository jockeys,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateJockeyStatusCommand>
{
    public async Task<Result> Handle(UpdateJockeyStatusCommand command, CancellationToken cancellationToken)
    {
        var jockey = await jockeys.GetByIdAsync(command.JockeyId, cancellationToken);
        if (jockey is null)
            return Result.Failure(JockeyErrors.NotFound(command.JockeyId));

        jockey.ChangeStatus(command.Status);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
