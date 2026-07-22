using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class PredictionRewardQueries(PredictionDbContext context) : IPredictionRewardQueries
{
    public async Task<IReadOnlyList<PredictionRewardDto>> GetMyRewardsAsync(
        Guid spectatorUserId, CancellationToken cancellationToken = default)
    {
        var rewards = await context.PredictionRewards
            .AsNoTracking()
            .Where(x => x.SpectatorUserId == spectatorUserId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return rewards.Select(r => new PredictionRewardDto(
            r.Id, r.PredictionId, r.SpectatorUserId, (short)r.RewardType, r.RewardType.ToString(),
            r.Amount, (short)r.Status, r.Status.ToString(), r.CreatedAtUtc)).ToList();
    }
}
