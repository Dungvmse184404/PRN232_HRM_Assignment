using HRM.Assignment.Prediction.Domain.Forecasts;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IRaceForecastRepository
{
    /// <summary>Latest forecast for a race (with its horse rows), or null. Used for cache reuse.</summary>
    Task<RaceForecast?> GetLatestByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default);

    void Add(RaceForecast forecast);

    void Remove(RaceForecast forecast);
}
