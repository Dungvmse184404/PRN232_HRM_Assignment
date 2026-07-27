using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IPredictionQueries
{
    /// <summary>Spectator's own predictions, reward attached if any (FR-34).</summary>
    Task<IReadOnlyList<MyPredictionDto>> GetMyPredictionsAsync(
        Guid spectatorUserId, CancellationToken cancellationToken = default);

    /// <summary>All predictions across all spectators (FR-36, Admin).</summary>
    Task<IReadOnlyList<PredictionDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>"Xem ngựa đã đặt cược" - số dự đoán theo từng ngựa cho 1 cuộc đua.</summary>
    Task<RaceHorseBetsSummaryDto> GetRaceHorseBetsAsync(
        Guid raceId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Đếm + tổng stake các cược Status==Submitted (chưa chấm/chưa hoàn) của 1 race - dùng cho
    /// popup "sẽ hoàn X tiền cho Y người" khi Admin hủy race, và phát hiện cược chưa hoàn sau hủy.
    /// </summary>
    Task<PendingBetsSummaryDto> GetPendingBetsSummaryAsync(
        Guid raceId, CancellationToken cancellationToken = default);
}
