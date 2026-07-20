namespace HRM.Assignment.Identity.Application.Common.Abstractions;

/// <summary>
/// Application-side port for the synchronous call to Horse's gRPC <c>HorseLookup</c> service
/// (see BuildingBlocks.Contracts/Grpc/Horse/horse_lookup.proto). Kept gRPC-agnostic here so
/// Application has no dependency on transport concerns — Infrastructure implements it.
/// </summary>
public interface IHorseLookupClient
{
    /// <summary>
    /// Active horses currently owned by <paramref name="ownerUserId"/>. Returns 0 (not an
    /// error) if Horse is unreachable — see <c>GrpcHorseLookupClient</c> for the trade-off.
    /// </summary>
    Task<int> CountActiveHorsesByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken = default);
}
