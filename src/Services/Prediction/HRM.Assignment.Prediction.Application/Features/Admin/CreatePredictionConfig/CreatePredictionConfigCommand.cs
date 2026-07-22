using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Application.Features.Admin.CreatePredictionConfig;

/// <summary>Admin tạo cấu hình dự đoán/cược cho 1 cuộc đua (FR-36).</summary>
public sealed record CreatePredictionConfigCommand(
    Guid RaceId,
    string? Rules,
    RewardType RewardType,
    decimal? RewardValue,
    DateTime? PredictionDeadline) : ICommand<PredictionConfigDto>;
