namespace HRM.Assignment.Prediction.Application.Common.Models;

public sealed record GradeRacePredictionsResultDto(
    Guid RaceId,
    Guid WinningHorseId,
    int TotalPredictions,
    int CorrectCount,
    int WrongCount,
    int RewardCreatedCount);
