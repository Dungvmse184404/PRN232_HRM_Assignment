using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Results;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

public class ResultQueries(RacingDbContext context) : IResultQueries
{
    public async Task<IEnumerable<RaceResultDto>> GetRaceResultsAsync(Guid raceId, CancellationToken cancellationToken = default)
    {
        return await context.Set<RaceResult>()
            .AsNoTracking()
            .Where(x => x.RaceId == raceId)
            .Select(x => new RaceResultDto(
                x.Id,
                x.RaceId,
                x.RaceEntryId,
                x.HorseId,
                x.JockeyId,
                x.FinishPosition,
                x.FinishTimeMs,
                (short)x.Status,
                x.Status.ToString(),
                x.ConfirmedBy,
                x.ConfirmedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<RaceReportDto?> GetRaceReportAsync(Guid raceId, CancellationToken cancellationToken = default)
    {
        return await context.Set<RaceReport>()
            .AsNoTracking()
            .Where(x => x.RaceId == raceId)
            .Select(x => new RaceReportDto(
                x.Id,
                x.RaceId,
                x.RefereeUserId,
                x.Summary,
                x.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
