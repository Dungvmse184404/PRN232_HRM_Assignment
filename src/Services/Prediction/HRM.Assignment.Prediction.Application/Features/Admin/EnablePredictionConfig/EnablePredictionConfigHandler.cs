using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Domain.Predictions;

namespace HRM.Assignment.Prediction.Application.Features.Admin.EnablePredictionConfig;

internal sealed class EnablePredictionConfigHandler(
    IPredictionConfigRepository configs,
    IUnitOfWork unitOfWork) : ICommandHandler<EnablePredictionConfigCommand>
{
    public async Task<Result> Handle(EnablePredictionConfigCommand command, CancellationToken cancellationToken)
    {
        var config = await configs.GetByIdAsync(command.ConfigId, cancellationToken);
        if (config is null)
            return Result.Failure(PredictionErrors.ConfigNotFound(command.ConfigId));

        config.Enable();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
