using Grpc.Core;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Horse;
using HRM.Assignment.Horse.Application.Common.Abstractions;

namespace HRM.Assignment.Horse.API.Grpc;

/// <summary>
/// gRPC server side of <c>HorseLookup</c> (see BuildingBlocks.Contracts/Grpc/Horse/horse_lookup.proto).
/// Lets other services check horse data synchronously instead of waiting on a RabbitMQ round
/// trip: Identity uses <c>CountActiveHorsesByOwner</c> before soft-deleting/locking an account;
/// Racing uses <c>GetHorsesByIds</c> to enrich race entries with horse names (ADR-0006).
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

    public override async Task<GetHorsesByIdsReply> GetHorsesByIds(
        GetHorsesByIdsRequest request, ServerCallContext context)
    {
        var ids = request.HorseIds
            .Select(id => Guid.TryParse(id, out var g) ? g : (Guid?)null)
            .Where(g => g.HasValue)
            .Select(g => g!.Value)
            .Distinct()
            .ToList();

        var summaries = await horseQueries.GetSummariesByIdsAsync(ids, context.CancellationToken);

        var reply = new GetHorsesByIdsReply();
        reply.Horses.AddRange(summaries.Select(h => new HorseSummary
        {
            HorseId = h.Id.ToString(),
            Name = h.Name,
            OwnerUserId = h.OwnerUserId.ToString(),
            IsActive = h.IsActive
        }));
        return reply;
    }
}
