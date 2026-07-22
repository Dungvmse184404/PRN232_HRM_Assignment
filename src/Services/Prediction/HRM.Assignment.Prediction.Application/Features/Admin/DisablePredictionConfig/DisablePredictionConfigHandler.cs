using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Domain.Predictions;

namespace HRM.Assignment.Prediction.Application.Features.Admin.DisablePredictionConfig;

internal sealed class DisablePredictionConfigHandler(
    IPredictionConfigRepository configs,
    IUnitOfWork unitOfWork) : ICommandHandler<DisablePredictionConfigCommand>
{
    public async Task<Result> Handle(DisablePredictionConfigCommand command, CancellationToken cancellationToken)
    {
        var config = await configs.GetByIdAsync(command.ConfigId, cancellationToken);
        if (config is null)
            return Result.Failure(PredictionErrors.ConfigNotFound(command.ConfigId));

        config.Disable();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
