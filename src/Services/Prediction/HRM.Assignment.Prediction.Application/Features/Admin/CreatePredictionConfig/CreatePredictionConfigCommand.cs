using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Application.Features.Admin.CreatePredictionConfig;

/// <summary>Admin tạo cấu hình dự đoán/cược cho 1 cuộc đua (FR-36/42).</summary>
/// <param name="HouseCutPercent">
/// Null = dùng mặc định hệ thống (7%, xem <see cref="CreatePredictionConfigHandler.DefaultHouseCutPercent"/>).
/// Admin có thể truyền giá trị khác (kể cả 0) để override.
/// </param>
public sealed record CreatePredictionConfigCommand(
    Guid RaceId,
    string? Rules,
    RewardType RewardType,
    decimal? RewardValue,
    DateTime? PredictionDeadline,
    decimal? MinStake,
    decimal? MaxStake,
    decimal? HouseCutPercent) : ICommand<PredictionConfigDto>;
