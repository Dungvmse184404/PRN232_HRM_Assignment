namespace HRM.Assignment.Horse.Application.Common.Abstractions;

/// <summary>
/// Application-side port for the synchronous call to Identity's gRPC <c>UserLookup</c> service
/// (see BuildingBlocks.Contracts/Grpc/Identity/user_lookup.proto). Kept gRPC-agnostic here so
/// Application has no dependency on transport concerns — Infrastructure implements it.
/// </summary>
public interface IUserLookupClient
{
    /// <summary>
    /// Resolves owner ids to display-ready summaries. Batched by design: pass every id a page
    /// needs in one call. Missing/unreachable ids are simply absent from the result — callers
    /// must treat enrichment as best-effort, not a source of truth.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, OwnerSummaryDto>> GetOwnersByIdsAsync(
        IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken = default);
}

public sealed record OwnerSummaryDto(Guid UserId, string Email, string FullName, bool IsActive);
