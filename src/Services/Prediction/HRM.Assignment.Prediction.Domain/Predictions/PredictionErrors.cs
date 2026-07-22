using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Prediction.Domain.Predictions;

public static class PredictionErrors
{
    public static Error NotFound(Guid id) =>
        new("Prediction.NotFound", $"Không tìm thấy dự đoán '{id}'.");

    public static readonly Error AlreadyPredicted =
        new("Prediction.AlreadyPredicted", "Bạn đã dự đoán cho cuộc đua này rồi.");

    public static readonly Error DeadlinePassed =
        new("Prediction.DeadlinePassed", "Đã quá hạn dự đoán cho cuộc đua này.");

    public static readonly Error NoPredictionsForRace =
        new("Prediction.NoPredictionsForRace", "Chưa có dự đoán nào cho cuộc đua này.");

    public static Error ConfigNotFound(Guid id) =>
        new("PredictionConfig.NotFound", $"Không tìm thấy cấu hình dự đoán '{id}'.");

    public static readonly Error ConfigAlreadyActive =
        new("PredictionConfig.Conflict", "Cuộc đua này đã có cấu hình dự đoán đang hoạt động.");

    public static Error RewardNotFound(Guid id) =>
        new("PredictionReward.NotFound", $"Không tìm thấy phần thưởng dự đoán '{id}'.");
}
