using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Races;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class RaceRepository(RacingDbContext context) : IRaceRepository
{
    public Task<Race?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Races
            .Include(r => r.Rounds)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public void Add(Race race) => context.Races.Add(race);
}
