using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IJockeyRepository
{
    Task<Jockey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Jockey?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    void Add(Jockey jockey);
}
