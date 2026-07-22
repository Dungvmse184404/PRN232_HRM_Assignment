using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Identity;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Racing.Infrastructure.Grpc;

/// <summary>
/// Calls Identity's <c>UserLookup</c> gRPC service (address: <c>Grpc:IdentityUserLookupUrl</c>).
/// Best-effort: if Identity is unreachable, logs a warning and returns an empty result instead
/// of throwing — owner/referee-name enrichment is a display nicety, not something Racing's own
/// reads should fail over (see ADR-0006).
/// </summary>
internal sealed class GrpcUserLookupClient(
    UserLookup.UserLookupClient client,
    ILogger<GrpcUserLookupClient> logger) : IUserLookupClient
{
    public async Task<IReadOnlyDictionary<Guid, UserSummaryDto>> GetUsersByIdsAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
            return new Dictionary<Guid, UserSummaryDto>();

        var request = new GetUsersByIdsRequest();
        request.UserIds.AddRange(userIds.Distinct().Select(id => id.ToString()));

        try
        {
            var reply = await client.GetUsersByIdsAsync(request, cancellationToken: cancellationToken);
            return reply.Users
                .Where(u => Guid.TryParse(u.UserId, out _))
                .ToDictionary(
                    u => Guid.Parse(u.UserId),
                    u => new UserSummaryDto(Guid.Parse(u.UserId), u.Email, u.FullName, u.IsActive));
        }
        catch (RpcException ex)
        {
            logger.LogWarning(ex, "UserLookup gRPC call to Identity failed; user info will be omitted.");
            return new Dictionary<Guid, UserSummaryDto>();
        }
    }
}
