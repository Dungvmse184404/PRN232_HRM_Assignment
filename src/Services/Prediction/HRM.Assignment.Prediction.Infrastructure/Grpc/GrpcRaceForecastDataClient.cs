using System.Globalization;
using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Racing;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Models;
using Microsoft.Extensions.Logging;
using AppHorseInput = HRM.Assignment.Prediction.Application.Common.Models.HorseForecastInput;

namespace HRM.Assignment.Prediction.Infrastructure.Grpc;

/// <summary>
/// Calls Racing's <c>RaceForecastData</c> gRPC service (address: <c>Grpc:RaceForecastDataUrl</c>)
/// to gather the race field + season/jockey stats for the AI prompt. Returns null if Racing is
/// unreachable or the race does not exist - the handler turns that into a clean failure result.
/// </summary>
internal sealed class GrpcRaceForecastDataClient(
    RaceForecastData.RaceForecastDataClient client,
    ILogger<GrpcRaceForecastDataClient> logger) : IRaceForecastDataClient
{
    public async Task<RaceForecastInputData?> GetRaceForecastDataAsync(
        Guid raceId, CancellationToken cancellationToken = default)
    {
        try
        {
            var reply = await client.GetRaceForecastDataAsync(
                new GetRaceForecastDataRequest { RaceId = raceId.ToString() },
                cancellationToken: cancellationToken);

            if (!reply.Found) return null;

            var scheduled = DateTime.TryParse(
                reply.ScheduledStart, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var s)
                ? s
                : default;

            var horses = reply.Horses.Select(h => new AppHorseInput(
                Guid.TryParse(h.HorseId, out var hid) ? hid : Guid.Empty,
                string.IsNullOrWhiteSpace(h.HorseName) ? null : h.HorseName,
                Guid.TryParse(h.JockeyId, out var jid) ? jid : null,
                string.IsNullOrWhiteSpace(h.JockeyName) ? null : h.JockeyName,
                h.LaneNo == 0 ? null : h.LaneNo,
                h.SeasonRaces,
                h.SeasonWins,
                h.SeasonTop3,
                h.SeasonPoints,
                h.JockeyWinRate,
                h.JockeyAvgRank))
                .Where(h => h.HorseId != Guid.Empty)
                .ToList();

            return new RaceForecastInputData(
                raceId, reply.RaceName, reply.TrackName, reply.DistanceM, scheduled, horses);
        }
        catch (RpcException ex)
        {
            logger.LogWarning(ex, "RaceForecastData gRPC call to Racing failed for race {RaceId}.", raceId);
            return null;
        }
    }
}
