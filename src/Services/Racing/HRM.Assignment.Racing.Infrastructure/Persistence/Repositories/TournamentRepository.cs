using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Tournaments;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class TournamentRepository(RacingDbContext context) : ITournamentRepository
{
    public Task<Tournament?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Tournaments.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<int> CountRacesAsync(Guid tournamentId, CancellationToken cancellationToken = default) =>
        context.Races.CountAsync(r => r.TournamentId == tournamentId, cancellationToken);

    public void Add(Tournament tournament) => context.Tournaments.Add(tournament);
}
