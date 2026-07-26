using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IJockeyRepository
{
    Task<Jockey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Jockey?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Batch-resolves jockey display names by their (local) jockey ids - i.e. the value stored on
    /// <c>RaceEntry.JockeyId</c>, which is the Jockey aggregate Id, NOT the Identity user id.
    /// Used to enrich entry/result DTOs. Missing ids are simply absent from the result.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, string>> GetNamesByIdsAsync(
        IReadOnlyCollection<Guid> jockeyIds, CancellationToken cancellationToken = default);

    void Add(Jockey jockey);
}
