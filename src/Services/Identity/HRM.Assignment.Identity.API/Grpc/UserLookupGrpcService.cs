using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Identity;
using HRM.Assignment.Identity.Application.Common.Abstractions;

namespace HRM.Assignment.Identity.API.Grpc;

/// <summary>
/// gRPC server side of <c>UserLookup</c> (see BuildingBlocks.Contracts/Grpc/Identity/user_lookup.proto).
/// Lets other services (currently Horse) resolve a Guid <c>owner_user_id</c> into a display-ready
/// summary synchronously, instead of only carrying an opaque id (ADR-0001: no cross-service FK).
/// </summary>
internal sealed class UserLookupGrpcService(IUserQueries userQueries) : UserLookup.UserLookupBase
{
    public override async Task<GetUsersByIdsReply> GetUsersByIds(GetUsersByIdsRequest request, ServerCallContext context)
    {
        var ids = request.UserIds
            .Select(id => Guid.TryParse(id, out var guid) ? guid : (Guid?)null)
            .Where(id => id is not null)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();

        var users = await userQueries.GetByIdsAsync(ids, context.CancellationToken);

        var reply = new GetUsersByIdsReply();
        reply.Users.AddRange(users.Select(u => new UserSummary
        {
            UserId = u.Id.ToString(),
            Email = u.Email,
            FullName = u.FullName,
            IsActive = u.IsActive
        }));
        return reply;
    }
}
