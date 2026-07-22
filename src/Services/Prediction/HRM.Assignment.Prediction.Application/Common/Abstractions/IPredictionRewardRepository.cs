using HRM.Assignment.Prediction.Domain.Predictions;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IPredictionRewardRepository
{
    Task<PredictionReward?> GetByIdAndSpectatorAsync(
        Guid id, Guid spectatorUserId, CancellationToken cancellationToken = default);

    Task<bool> ExistsForPredictionAsync(Guid predictionId, CancellationToken cancellationToken = default);

    void Add(PredictionReward reward);
}
