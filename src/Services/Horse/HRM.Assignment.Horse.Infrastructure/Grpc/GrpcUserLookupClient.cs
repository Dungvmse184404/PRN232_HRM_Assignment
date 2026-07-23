using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Identity;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Horse.Infrastructure.Grpc;

/// <summary>
/// Calls Identity's <c>UserLookup</c> gRPC service (address: <c>Grpc:IdentityUserLookupUrl</c>).
/// Best-effort: if Identity is unreachable, logs a warning and returns an empty result instead
/// of throwing - owner enrichment is a display nicety, not something Horse's own reads should
/// fail over.
/// </summary>
internal sealed class GrpcUserLookupClient(
    UserLookup.UserLookupClient client,
    ILogger<GrpcUserLookupClient> logger) : IUserLookupClient
{
    public async Task<IReadOnlyDictionary<Guid, OwnerSummaryDto>> GetOwnersByIdsAsync(
        IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken = default)
    {
        if (ownerUserIds.Count == 0)
            return new Dictionary<Guid, OwnerSummaryDto>();

        var request = new GetUsersByIdsRequest();
        request.UserIds.AddRange(ownerUserIds.Distinct().Select(id => id.ToString()));

        try
        {
            var reply = await client.GetUsersByIdsAsync(request, cancellationToken: cancellationToken);
            return reply.Users
                .Where(u => Guid.TryParse(u.UserId, out _))
                .ToDictionary(
                    u => Guid.Parse(u.UserId),
                    u => new OwnerSummaryDto(Guid.Parse(u.UserId), u.Email, u.FullName, u.IsActive));
        }
        catch (RpcException ex)
        {
            logger.LogWarning(ex, "UserLookup gRPC call to Identity failed; owner info will be omitted.");
            return new Dictionary<Guid, OwnerSummaryDto>();
        }
    }
}
