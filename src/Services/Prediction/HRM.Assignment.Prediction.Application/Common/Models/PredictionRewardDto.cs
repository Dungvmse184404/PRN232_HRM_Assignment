namespace HRM.Assignment.Prediction.Application.Common.Models;

public sealed record PredictionRewardDto(
    Guid Id,
    Guid PredictionId,
    Guid SpectatorUserId,
    short RewardType,
    string RewardTypeName,
    decimal? Amount,
    short Status,
    string StatusName,
    DateTime CreatedAtUtc);
