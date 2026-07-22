using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IPredictionQueries
{
    /// <summary>Spectator's own predictions, reward attached if any (FR-34).</summary>
    Task<IReadOnlyList<MyPredictionDto>> GetMyPredictionsAsync(
        Guid spectatorUserId, CancellationToken cancellationToken = default);

    /// <summary>All predictions across all spectators (FR-36, Admin).</summary>
    Task<IReadOnlyList<PredictionDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>"Xem ngựa đã đặt cược" — số dự đoán theo từng ngựa cho 1 cuộc đua.</summary>
    Task<RaceHorseBetsSummaryDto> GetRaceHorseBetsAsync(
        Guid raceId, CancellationToken cancellationToken = default);
}
