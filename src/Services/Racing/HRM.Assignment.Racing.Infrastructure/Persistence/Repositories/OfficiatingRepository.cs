using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Officiating;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class OfficiatingRepository(RacingDbContext context) : IOfficiatingRepository
{
    public Task<RefereeAssignment?> GetAssignmentAsync(Guid raceId, Guid refereeUserId, CancellationToken cancellationToken = default) =>
        context.Set<RefereeAssignment>().FirstOrDefaultAsync(x => x.RaceId == raceId && x.RefereeUserId == refereeUserId, cancellationToken);

    public Task<bool> ExistsAssignmentAsync(Guid raceId, Guid refereeUserId, CancellationToken cancellationToken = default) =>
        context.Set<RefereeAssignment>().AnyAsync(x => x.RaceId == raceId && x.RefereeUserId == refereeUserId, cancellationToken);

    public Task<Guid> GetRaceIdByEntryAsync(Guid raceEntryId, CancellationToken cancellationToken = default) =>
        context.Set<HRM.Assignment.Racing.Domain.Entries.RaceEntry>().Where(x => x.Id == raceEntryId).Select(x => x.RaceId).FirstOrDefaultAsync(cancellationToken);

    public void AddAssignment(RefereeAssignment assignment) => context.Set<RefereeAssignment>().Add(assignment);
    public void AddInspection(HorseInspection inspection) => context.Set<HorseInspection>().Add(inspection);
    public void AddViolation(Violation violation) => context.Set<Violation>().Add(violation);
}
