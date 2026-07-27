namespace HRM.Assignment.Prediction.Application.Common.Models;

/// <summary>
/// Tổng hợp các cược đang chờ chấm/hoàn (Status == Submitted) của 1 race - dùng để: (1) FE hiển thị
/// popup "sẽ hoàn X điểm cho Y người" trước khi Admin hủy race, (2) phát hiện race đã Cancelled
/// nhưng vẫn còn cược chưa hoàn tiền (do bước refund bị lỗi giữa chừng).
/// </summary>
public sealed record PendingBetsSummaryDto(
    Guid RaceId,
    int PendingCount,
    decimal TotalStake);
