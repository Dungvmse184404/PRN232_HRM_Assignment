using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

/// <summary>
/// Read side for the AI win-probability forecast: gathers the race field plus each horse's
/// season history and jockey form in one query. Horse-name enrichment (Horse gRPC) is done by
/// the caller (gRPC service), not here - this stays a pure Racing-DB read.
/// </summary>
public interface IRaceForecastQueries
{
    /// <returns>null if the race id does not exist.</returns>
    Task<RaceForecastDataDto?> GetRaceForecastDataAsync(Guid raceId, CancellationToken cancellationToken = default);
}
