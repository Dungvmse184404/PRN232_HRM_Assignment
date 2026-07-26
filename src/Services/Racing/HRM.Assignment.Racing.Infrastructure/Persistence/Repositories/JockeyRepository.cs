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

    public async Task<IReadOnlyDictionary<Guid, string>> GetNamesByIdsAsync(
        IReadOnlyCollection<Guid> jockeyIds, CancellationToken cancellationToken = default)
    {
        if (jockeyIds.Count == 0)
            return new Dictionary<Guid, string>();

        return await context.Jockeys.AsNoTracking()
            .Where(j => jockeyIds.Contains(j.Id))
            .ToDictionaryAsync(j => j.Id, j => j.FullName, cancellationToken);
    }

    public void Add(Jockey jockey) => context.Jockeys.Add(jockey);
}
