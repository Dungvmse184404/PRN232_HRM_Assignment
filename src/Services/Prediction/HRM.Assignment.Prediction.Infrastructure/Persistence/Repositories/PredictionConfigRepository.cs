using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class PredictionConfigRepository(PredictionDbContext context) : IPredictionConfigRepository
{
    public Task<PredictionConfig?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.PredictionConfigs.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<PredictionConfig?> GetActiveByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        context.PredictionConfigs
            .Where(x => x.RaceId == raceId && x.IsActive)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> HasActiveForRaceAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        context.PredictionConfigs.AnyAsync(x => x.RaceId == raceId && x.IsActive, cancellationToken);

    public void Add(PredictionConfig config) => context.PredictionConfigs.Add(config);
}
