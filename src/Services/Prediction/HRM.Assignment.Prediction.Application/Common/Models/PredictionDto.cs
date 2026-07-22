namespace HRM.Assignment.Prediction.Application.Common.Models;

/// <summary>Admin-facing view of a single prediction (no reward join).</summary>
public sealed record PredictionDto(
    Guid Id,
    Guid RaceId,
    Guid SpectatorUserId,
    Guid PredictedWinnerHorseId,
    short Status,
    string StatusName,
    DateTime CreatedAtUtc,
    DateTime? LockedAtUtc);

/// <summary>Spectator's own prediction, with the reward attached if one was granted.</summary>
public sealed record MyPredictionDto(
    Guid Id,
    Guid RaceId,
    Guid PredictedWinnerHorseId,
    short Status,
    string StatusName,
    DateTime CreatedAtUtc,
    DateTime? LockedAtUtc,
    PredictionRewardDto? Reward);
