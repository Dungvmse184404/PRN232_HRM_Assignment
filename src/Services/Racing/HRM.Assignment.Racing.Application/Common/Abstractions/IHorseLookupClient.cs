namespace HRM.Assignment.Racing.Application.Common.Abstractions;

/// <summary>
/// Application-side port for the synchronous call to Horse's gRPC <c>HorseLookup</c> service
/// (see BuildingBlocks.Contracts/Grpc/Horse/horse_lookup.proto). Kept gRPC-agnostic here so
/// Application has no dependency on transport concerns - Infrastructure implements it.
/// Mirrors Horse's own <c>IUserLookupClient</c> pattern (see ADR-0006).
/// </summary>
public interface IHorseLookupClient
{
    /// <summary>
    /// Resolves horse ids to display-ready summaries. Batched by design: pass every id a page
    /// needs in one call. Missing/unreachable ids are simply absent from the result - callers
    /// must treat enrichment as best-effort, not a source of truth.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, HorseSummaryDto>> GetHorsesByIdsAsync(
        IReadOnlyCollection<Guid> horseIds, CancellationToken cancellationToken = default);
}

public sealed record HorseSummaryDto(Guid HorseId, string Name, Guid OwnerUserId, bool IsActive);
