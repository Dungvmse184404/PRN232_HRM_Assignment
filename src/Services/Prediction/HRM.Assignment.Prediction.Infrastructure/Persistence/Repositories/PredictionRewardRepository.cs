using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class PredictionRewardRepository(PredictionDbContext context) : IPredictionRewardRepository
{
    public Task<PredictionReward?> GetByIdAndSpectatorAsync(
        Guid id, Guid spectatorUserId, CancellationToken cancellationToken = default) =>
        context.PredictionRewards.FirstOrDefaultAsync(
            x => x.Id == id && x.SpectatorUserId == spectatorUserId, cancellationToken);

    public Task<bool> ExistsForPredictionAsync(Guid predictionId, CancellationToken cancellationToken = default) =>
        context.PredictionRewards.AnyAsync(x => x.PredictionId == predictionId, cancellationToken);

    public void Add(PredictionReward reward) => context.PredictionRewards.Add(reward);
}
