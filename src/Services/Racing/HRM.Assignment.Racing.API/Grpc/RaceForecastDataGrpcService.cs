using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Racing;
using HRM.Assignment.Racing.Application.Common.Abstractions;

namespace HRM.Assignment.Racing.API.Grpc;

/// <summary>
/// gRPC server side of <c>RaceForecastData</c> (see BuildingBlocks.Contracts/Grpc/Racing/
/// race_forecast_data.proto). Serves the Prediction service the full race field + season/jockey
/// stats in one call so it can build the AI win-probability prompt. Horse names are enriched
/// best-effort via Horse's <c>HorseLookup</c> (ADR-0006) - missing names come back empty.
/// </summary>
internal sealed class RaceForecastDataGrpcService(
    IRaceForecastQueries forecastQueries,
    IHorseLookupClient horseLookup) : RaceForecastData.RaceForecastDataBase
{
    public override async Task<GetRaceForecastDataReply> GetRaceForecastData(
        GetRaceForecastDataRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.RaceId, out var raceId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "race_id must be a valid GUID."));

        var data = await forecastQueries.GetRaceForecastDataAsync(raceId, context.CancellationToken);
        if (data is null)
            return new GetRaceForecastDataReply { Found = false, RaceId = request.RaceId };

        // Best-effort horse-name enrichment (empty if Horse service is unreachable).
        var horseIds = data.Horses.Select(h => h.HorseId).Distinct().ToList();
        var names = await horseLookup.GetHorsesByIdsAsync(horseIds, context.CancellationToken);

        var reply = new GetRaceForecastDataReply
        {
            Found = true,
            RaceId = data.RaceId.ToString(),
            RaceName = data.RaceName,
            TrackName = data.TrackName,
            DistanceM = data.DistanceM,
            ScheduledStart = data.ScheduledStartUtc.ToUniversalTime().ToString("O")
        };

        reply.Horses.AddRange(data.Horses.Select(h => new HorseForecastInput
        {
            HorseId = h.HorseId.ToString(),
            HorseName = h.HorseName
                        ?? (names.TryGetValue(h.HorseId, out var s) ? s.Name : string.Empty),
            JockeyId = h.JockeyId?.ToString() ?? string.Empty,
            JockeyName = h.JockeyName ?? string.Empty,
            LaneNo = h.LaneNo ?? 0,
            SeasonRaces = h.SeasonRaces,
            SeasonWins = h.SeasonWins,
            SeasonTop3 = h.SeasonTop3,
            SeasonPoints = h.SeasonPoints,
            JockeyWinRate = h.JockeyWinRate,
            JockeyAvgRank = h.JockeyAvgRank
        }));

        return reply;
    }
}
