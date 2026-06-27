using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IRaceRepository
{
    Task<Race?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(Race race);
}
