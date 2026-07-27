namespace HRM.Assignment.Prediction.Application.Common.Models;

public sealed record CancelRacePredictionsResultDto(
    Guid RaceId,
    int RefundedCount,
    decimal TotalRefunded);
