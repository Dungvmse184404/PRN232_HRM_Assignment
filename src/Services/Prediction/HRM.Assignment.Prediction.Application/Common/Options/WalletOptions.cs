namespace HRM.Assignment.Prediction.Application.Common.Options;

/// <summary>
/// Cấu hình ví điểm ảo (FR-37). Đọc từ appsettings section "Wallet". Dùng bởi
/// <c>UserRegisteredConsumer</c> (cấp ví lúc đăng ký) và bởi cơ chế fallback tự tạo ví khi
/// spectator đặt cược/xem ví mà chưa có ví (vd consumer chưa kịp chạy hoặc lỗi lúc đăng ký -
/// xem PREDICTION_BETTING_PLAN.md).
/// </summary>
public sealed class WalletOptions
{
    public const string SectionName = "Wallet";

    /// <summary>Số điểm ảo cấp ban đầu cho 1 ví mới. Mặc định 1000 nếu không cấu hình.</summary>
    public decimal InitialBalance { get; init; } = 1000m;
}
