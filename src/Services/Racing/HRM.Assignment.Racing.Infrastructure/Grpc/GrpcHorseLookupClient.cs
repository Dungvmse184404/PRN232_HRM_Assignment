using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Horse;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Racing.Infrastructure.Grpc;

/// <summary>
/// Calls Horse's <c>HorseLookup</c> gRPC service (address: <c>Grpc:HorseLookupUrl</c>).
/// Best-effort: if Horse is unreachable, logs a warning and returns an empty result instead
/// of throwing - horse-name enrichment is a display nicety, not something Racing's own reads
/// should fail over (see ADR-0006).
/// </summary>
internal sealed class GrpcHorseLookupClient(
    HorseLookup.HorseLookupClient client,
    ILogger<GrpcHorseLookupClient> logger) : IHorseLookupClient
{
    public async Task<IReadOnlyDictionary<Guid, HorseSummaryDto>> GetHorsesByIdsAsync(
        IReadOnlyCollection<Guid> horseIds, CancellationToken cancellationToken = default)
    {
        if (horseIds.Count == 0)
            return new Dictionary<Guid, HorseSummaryDto>();

        var request = new GetHorsesByIdsRequest();
        request.HorseIds.AddRange(horseIds.Distinct().Select(id => id.ToString()));

        try
        {
            var reply = await client.GetHorsesByIdsAsync(request, cancellationToken: cancellationToken);
            return reply.Horses
                .Where(h => Guid.TryParse(h.HorseId, out _) && Guid.TryParse(h.OwnerUserId, out _))
                .ToDictionary(
                    h => Guid.Parse(h.HorseId),
                    h => new HorseSummaryDto(Guid.Parse(h.HorseId), h.Name, Guid.Parse(h.OwnerUserId), h.IsActive));
        }
        catch (RpcException ex)
        {
            logger.LogWarning(ex, "HorseLookup gRPC call to Horse failed; horse info will be omitted.");
            return new Dictionary<Guid, HorseSummaryDto>();
        }
    }
}
