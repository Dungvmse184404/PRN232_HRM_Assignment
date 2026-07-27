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

    public static readonly Error WalletNotFound =
        new("Wallet.NotFound", "Không tìm thấy ví điểm của bạn.");

    public static readonly Error InsufficientBalance =
        new("Wallet.InsufficientBalance", "Số dư ví không đủ để dự đoán.");

    public static Error StakeBelowMinimum(decimal minStake) =>
        new("Prediction.StakeBelowMinimum", $"Số điểm dự đoán phải tối thiểu {minStake}.");

    public static Error StakeAboveMaximum(decimal maxStake) =>
        new("Prediction.StakeAboveMaximum", $"Số điểm dự đoán tối đa cho phép là {maxStake}.");

    public static readonly Error InvalidAdjustmentAmount =
        new("Wallet.InvalidAdjustmentAmount", "Số điểm điều chỉnh không được bằng 0.");
}
