using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Jockeys;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class JockeyRepository(RacingDbContext context) : IJockeyRepository
{
    public Task<Jockey?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Jockeys.FirstOrDefaultAsync(j => j.Id == id, cancellationToken);

    public Task<Jockey?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        context.Jockeys.FirstOrDefaultAsync(j => j.UserId == userId, cancellationToken);

    public void Add(Jockey jockey) => context.Jockeys.Add(jockey);
}
