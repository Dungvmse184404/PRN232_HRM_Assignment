using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IPredictionRewardQueries
{
    Task<IReadOnlyList<PredictionRewardDto>> GetMyRewardsAsync(
        Guid spectatorUserId, CancellationToken cancellationToken = default);
}
