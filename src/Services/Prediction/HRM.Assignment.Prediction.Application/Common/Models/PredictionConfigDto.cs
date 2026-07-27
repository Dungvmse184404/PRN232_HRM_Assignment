namespace HRM.Assignment.Prediction.Application.Common.Models;

public sealed record PredictionConfigDto(
    Guid Id,
    Guid RaceId,
    string? Rules,
    short RewardType,
    string RewardTypeName,
    decimal? RewardValue,
    DateTime? PredictionDeadline,
    decimal? MinStake,
    decimal? MaxStake,
    decimal HouseCutPercent,
    bool IsActive,
    Guid CreatedBy,
    DateTime CreatedAtUtc);
