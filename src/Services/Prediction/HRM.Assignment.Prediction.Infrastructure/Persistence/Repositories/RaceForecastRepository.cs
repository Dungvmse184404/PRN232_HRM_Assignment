using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Domain.Forecasts;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class RaceForecastRepository(PredictionDbContext context) : IRaceForecastRepository
{
    public Task<RaceForecast?> GetLatestByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        context.RaceForecasts
            .Include(f => f.Horses)
            .Where(f => f.RaceId == raceId)
            .OrderByDescending(f => f.GeneratedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public void Add(RaceForecast forecast) => context.RaceForecasts.Add(forecast);

    public void Remove(RaceForecast forecast) => context.RaceForecasts.Remove(forecast);
}
