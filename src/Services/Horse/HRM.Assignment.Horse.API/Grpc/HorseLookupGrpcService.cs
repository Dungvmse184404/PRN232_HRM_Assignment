using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Horse;
using HRM.Assignment.Horse.Application.Common.Abstractions;

namespace HRM.Assignment.Horse.API.Grpc;

/// <summary>
/// gRPC server side of <c>HorseLookup</c> (see BuildingBlocks.Contracts/Grpc/Horse/horse_lookup.proto).
/// Lets other services (currently Identity) check a user's active horses synchronously —
/// e.g. before soft-deleting/locking an account — instead of waiting on a RabbitMQ round trip.
/// </summary>
internal sealed class HorseLookupGrpcService(IHorseQueries horseQueries) : HorseLookup.HorseLookupBase
{
    public override async Task<CountActiveHorsesByOwnerReply> CountActiveHorsesByOwner(
        CountActiveHorsesByOwnerRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.OwnerUserId, out var ownerUserId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "owner_user_id must be a valid GUID."));

        var count = await horseQueries.CountActiveByOwnerAsync(ownerUserId, context.CancellationToken);
        return new CountActiveHorsesByOwnerReply { Count = count };
    }
}
