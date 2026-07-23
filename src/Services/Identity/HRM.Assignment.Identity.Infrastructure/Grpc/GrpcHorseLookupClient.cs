using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Horse;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Identity.Infrastructure.Grpc;

/// <summary>
/// Calls Horse's <c>HorseLookup</c> gRPC service (address: <c>Grpc:HorseLookupUrl</c>).
/// Fails open: if Horse is unreachable, logs a warning and reports 0 active horses rather
/// than throwing. Matches the project's existing stance on cross-service consistency
/// (ADR-0001 - no cross-service FK, references are eventually consistent) - Horse being
/// briefly down should not block Identity's own account admin actions.
/// </summary>
internal sealed class GrpcHorseLookupClient(
    HorseLookup.HorseLookupClient client,
    ILogger<GrpcHorseLookupClient> logger) : IHorseLookupClient
{
    public async Task<int> CountActiveHorsesByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        try
        {
            var reply = await client.CountActiveHorsesByOwnerAsync(
                new CountActiveHorsesByOwnerRequest { OwnerUserId = ownerUserId.ToString() },
                cancellationToken: cancellationToken);
            return reply.Count;
        }
        catch (RpcException ex)
        {
            logger.LogWarning(ex, "HorseLookup gRPC call to Horse failed; assuming 0 active horses.");
            return 0;
        }
    }
}
