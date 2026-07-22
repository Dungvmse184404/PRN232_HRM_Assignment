using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions;

namespace HRM.Assignment.Prediction.Application.Features.Admin.CreatePredictionConfig;

internal sealed class CreatePredictionConfigHandler(
    IPredictionConfigRepository configs,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<CreatePredictionConfigCommand, PredictionConfigDto>
{
    public async Task<Result<PredictionConfigDto>> Handle(
        CreatePredictionConfigCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } adminUserId)
            return Result.Failure<PredictionConfigDto>(Error.Unauthorized("Cần đăng nhập."));

        if (await configs.HasActiveForRaceAsync(command.RaceId, cancellationToken))
            return Result.Failure<PredictionConfigDto>(PredictionErrors.ConfigAlreadyActive);

        var config = PredictionConfig.Create(
            command.RaceId, command.Rules, command.RewardType,
            command.RewardValue, command.PredictionDeadline, adminUserId);

        configs.Add(config);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(config);
    }

    internal static PredictionConfigDto MapToDto(PredictionConfig c) => new(
        c.Id, c.RaceId, c.Rules, (short)c.RewardType, c.RewardType.ToString(),
        c.RewardValue, c.PredictionDeadline, c.IsActive, c.CreatedBy, c.CreatedAtUtc);
}
