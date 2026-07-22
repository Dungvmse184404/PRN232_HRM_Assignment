using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface ITournamentRepository
{
    Task<Tournament?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> CountRacesAsync(Guid tournamentId, CancellationToken cancellationToken = default);
    void Add(Tournament tournament);
}
