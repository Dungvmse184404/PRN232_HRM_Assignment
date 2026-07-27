using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class PredictionConfigQueries(PredictionDbContext context) : IPredictionConfigQueries
{
    public async Task<IReadOnlyList<PredictionConfigDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var configs = await context.PredictionConfigs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return configs.Select(c => new PredictionConfigDto(
            c.Id, c.RaceId, c.Rules, (short)c.RewardType, c.RewardType.ToString(),
            c.RewardValue, c.PredictionDeadline, c.MinStake, c.MaxStake, c.HouseCutPercent,
            c.IsActive, c.CreatedBy, c.CreatedAtUtc)).ToList();
    }
}
