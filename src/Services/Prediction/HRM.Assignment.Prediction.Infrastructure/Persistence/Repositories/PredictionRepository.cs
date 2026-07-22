using HRM.Assignment.Prediction.Application.Common.Abstractions;
using Microsoft.EntityFrameworkCore;
using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class PredictionRepository(PredictionDbContext context) : IPredictionRepository
{
    public Task<PredictionEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Predictions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<PredictionEntity?> GetByRaceAndSpectatorAsync(
        Guid raceId, Guid spectatorUserId, CancellationToken cancellationToken = default) =>
        context.Predictions.FirstOrDefaultAsync(
            x => x.RaceId == raceId && x.SpectatorUserId == spectatorUserId, cancellationToken);

    public Task<List<PredictionEntity>> GetByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        context.Predictions.Where(x => x.RaceId == raceId).ToListAsync(cancellationToken);

    public void Add(PredictionEntity prediction) => context.Predictions.Add(prediction);
}
