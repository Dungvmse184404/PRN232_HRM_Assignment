using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class OfficiatingQueries(RacingDbContext context) : IOfficiatingQueries
{
    public async Task<IEnumerable<AssignedRaceDto>> GetAssignedRacesAsync(Guid refereeUserId, CancellationToken cancellationToken = default)
    {
        var raceIds = await context.Set<HRM.Assignment.Racing.Domain.Officiating.RefereeAssignment>()
            .AsNoTracking()
            .Where(x => x.RefereeUserId == refereeUserId)
            .Select(x => x.RaceId)
            .ToListAsync(cancellationToken);

        var races = await context.Set<HRM.Assignment.Racing.Domain.Races.Race>()
            .AsNoTracking()
            .Where(r => raceIds.Contains(r.Id))
            .Select(r => new AssignedRaceDto(
                r.Id,
                r.Id,
                refereeUserId,
                r.Name,
                r.ScheduledStart,
                HRM.Assignment.Racing.Domain.Enums.AssignmentStatus.Assigned,
                DateTime.UtcNow,
                context.Set<HRM.Assignment.Racing.Domain.Entries.RaceEntry>()
                    .Where(e => e.RaceId == r.Id)
                    .Select(e => new AssignedRaceEntryDto(
                        e.Id,
                        e.HorseId,
                        null,
                        e.JockeyId,
                        context.Set<HRM.Assignment.Racing.Domain.Jockeys.Jockey>().Where(j => j.Id == e.JockeyId).Select(j => j.FullName).FirstOrDefault(),
                        context.Set<HRM.Assignment.Racing.Domain.Officiating.HorseInspection>().Where(i => i.RaceEntryId == e.Id).Select(i => (short?)i.Result).FirstOrDefault(),
                        context.Set<HRM.Assignment.Racing.Domain.Officiating.HorseInspection>().Where(i => i.RaceEntryId == e.Id).Select(i => i.Note).FirstOrDefault()
                    )).ToList(),
                r.TournamentId,
                context.Tournaments.Where(t => t.Id == r.TournamentId).Select(t => t.Name).FirstOrDefault()
            ))
            .ToListAsync(cancellationToken);

        return races;
    }

    public async Task<IEnumerable<HorseInspectionDto>> GetInspectionsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default)
    {
        var query = from i in context.Set<HRM.Assignment.Racing.Domain.Officiating.HorseInspection>().AsNoTracking()
                    join re in context.Set<HRM.Assignment.Racing.Domain.Entries.RaceEntry>().AsNoTracking() on i.RaceEntryId equals re.Id
                    where re.RaceId == raceId
                    select new HorseInspectionDto(i.Id, i.RaceEntryId, i.RefereeUserId, (short)i.Result, i.Result.ToString(), i.Note, i.InspectedAtUtc);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ViolationDto>> GetViolationsByRaceAsync(Guid raceId, CancellationToken cancellationToken = default)
    {
        return await context.Set<HRM.Assignment.Racing.Domain.Officiating.Violation>()
            .AsNoTracking()
            .Where(x => x.RaceId == raceId)
            .Select(x => new ViolationDto(x.Id, x.RaceId, x.RaceEntryId, x.JockeyId, x.Type, (short)x.Severity, x.Severity.ToString(), x.Penalty, x.Note, x.RecordedBy, x.RecordedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
