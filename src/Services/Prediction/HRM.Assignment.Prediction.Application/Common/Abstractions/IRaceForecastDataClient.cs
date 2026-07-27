using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

/// <summary>
/// Application-side port for the synchronous call to Racing's gRPC <c>RaceForecastData</c> service
/// (see BuildingBlocks.Contracts/Grpc/Racing/race_forecast_data.proto). Kept transport-agnostic
/// here; Infrastructure implements it. Mirrors Racing's own <c>IHorseLookupClient</c> pattern.
/// </summary>
public interface IRaceForecastDataClient
{
    /// <returns>null if the race does not exist or Racing is unreachable.</returns>
    Task<RaceForecastInputData?> GetRaceForecastDataAsync(Guid raceId, CancellationToken cancellationToken = default);
}
