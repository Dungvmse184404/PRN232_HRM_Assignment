using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Results;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class ResultRepository(RacingDbContext context) : IResultRepository
{
    public Task<RaceResult?> GetRaceResultAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Set<RaceResult>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IEnumerable<RaceResult>> GetRaceResultsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default) =>
        await context.Set<RaceResult>().Where(x => x.RaceId == raceId).ToListAsync(cancellationToken);

    public void AddRaceReport(RaceReport report) => context.Set<RaceReport>().Add(report);
}
