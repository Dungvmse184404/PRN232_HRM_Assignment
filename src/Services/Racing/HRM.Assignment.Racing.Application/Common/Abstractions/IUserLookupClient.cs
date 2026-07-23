namespace HRM.Assignment.Racing.Application.Common.Abstractions;

/// <summary>
/// Application-side port for the synchronous call to Identity's gRPC <c>UserLookup</c> service
/// (see BuildingBlocks.Contracts/Grpc/Identity/user_lookup.proto). Kept gRPC-agnostic here so
/// Application has no dependency on transport concerns - Infrastructure implements it.
/// Mirrors Horse's own <c>IUserLookupClient</c> pattern (see ADR-0006).
/// </summary>
public interface IUserLookupClient
{
    /// <summary>
    /// Resolves user ids (owner, referee, ...) to display-ready summaries. Batched by design:
    /// pass every id a page needs in one call. Missing/unreachable ids are simply absent from
    /// the result - callers must treat enrichment as best-effort, not a source of truth.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, UserSummaryDto>> GetUsersByIdsAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default);
}

public sealed record UserSummaryDto(Guid UserId, string Email, string FullName, bool IsActive);
