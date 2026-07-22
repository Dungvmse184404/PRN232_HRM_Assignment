using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.SubmitPrediction;

/// <summary>Spectator đặt cược / dự đoán ngựa thắng cho 1 cuộc đua (FR-33).</summary>
public sealed record SubmitPredictionCommand(
    Guid RaceId,
    Guid PredictedWinnerHorseId) : ICommand<PredictionDto>;
