using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Prizes;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

public class ResultQueries(RacingDbContext context) : IResultQueries
{
    private static int PointsFor(int? finishPosition) => finishPosition switch
    {
        1 => 3,
        2 => 2,
        3 => 1,
        _ => 0
    };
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

    public async Task<RaceRoundResultsDto> GetRoundResultsAsync(Guid raceId, CancellationToken cancellationToken = default)
    {
        var rounds = await context.RaceRounds.AsNoTracking()
            .Where(r => r.RaceId == raceId)
            .OrderBy(r => r.RoundNumber)
            .ToListAsync(cancellationToken);

        var roundIds = rounds.Select(r => r.Id).ToList();

        var roundResults = roundIds.Count == 0
            ? new List<RaceRoundResult>()
            : await context.Set<RaceRoundResult>().AsNoTracking()
                .Where(rr => roundIds.Contains(rr.RoundId))
                .ToListAsync(cancellationToken);

        var roundGroups = rounds.Select(round => new RoundResultGroupDto(
            round.Id,
            round.RoundNumber,
            round.Name,
            roundResults
                .Where(rr => rr.RoundId == round.Id)
                .OrderBy(rr => rr.FinishPosition)
                .Select(rr => new RaceRoundResultRowDto(rr.RaceEntryId, rr.HorseId, rr.JockeyId, rr.FinishPosition, rr.Points))
                .ToList() as IReadOnlyList<RaceRoundResultRowDto>
        )).ToList();

        var raceResultsByEntry = await context.Set<RaceResult>().AsNoTracking()
            .Where(r => r.RaceId == raceId)
            .ToDictionaryAsync(r => r.RaceEntryId, cancellationToken);

        var totals = roundResults
            .GroupBy(rr => rr.RaceEntryId)
            .Select(g => new RaceEntryTotalDto(
                g.Key,
                g.First().HorseId,
                g.First().JockeyId,
                g.Sum(x => x.Points),
                raceResultsByEntry.TryGetValue(g.Key, out var rr) ? rr.FinishPosition : null
            ))
            .OrderByDescending(t => t.TotalPoints)
            .ThenBy(t => t.RaceEntryId)
            .ToList() as IReadOnlyList<RaceEntryTotalDto>;

        return new RaceRoundResultsDto(raceId, roundGroups, totals);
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

    public async Task<RaceResultsSummaryDto?> GetRaceResultsSummaryAsync(
        Guid raceId, bool includeUnpublished, CancellationToken cancellationToken = default)
    {
        var race = await context.Races.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == raceId, cancellationToken);
        if (race is null) return null;

        var resultsQuery = context.Set<RaceResult>().AsNoTracking().Where(r => r.RaceId == raceId);
        if (!includeUnpublished)
            resultsQuery = resultsQuery.Where(r => r.Status == ResultStatus.Published);

        var raceResults = await resultsQuery.OrderBy(r => r.FinishPosition).ToListAsync(cancellationToken);
        if (raceResults.Count == 0)
            return new RaceResultsSummaryDto(
                raceId, race.TournamentId, (short)ResultStatus.Pending, ResultStatus.Pending.ToString(),
                false, null, Array.Empty<RaceResultRowDto>());

        var prizesByRank = await context.Set<Prize>().AsNoTracking()
            .Where(p => p.RaceId == raceId)
            .ToDictionaryAsync(p => p.Rank, p => p.Amount, cancellationToken);

        var overallStatus = raceResults.Min(r => r.Status);
        var isOfficial = raceResults.All(r => r.Status == ResultStatus.Published);
        var publishedAt = raceResults.Where(r => r.PublishedAtUtc.HasValue).Select(r => r.PublishedAtUtc).Max();

        var rows = raceResults.Select(r => new RaceResultRowDto(
            r.FinishPosition,
            r.HorseId,
            r.JockeyId,
            r.FinishTimeMs,
            PointsFor(r.FinishPosition),
            r.FinishPosition.HasValue && prizesByRank.TryGetValue(r.FinishPosition.Value, out var amount) ? amount : 0m
        )).ToList();

        return new RaceResultsSummaryDto(
            raceId, race.TournamentId, (short)overallStatus, overallStatus.ToString(), isOfficial, publishedAt, rows);
    }

    public async Task<List<TournamentStandingRowDto>> GetTournamentStandingsAsync(
        Guid tournamentId, CancellationToken cancellationToken = default)
    {
        var standings = await context.Set<TournamentStanding>().AsNoTracking()
            .Where(s => s.TournamentId == tournamentId && s.HorseId != null)
            .ToListAsync(cancellationToken);

        if (standings.Count == 0) return new List<TournamentStandingRowDto>();

        var horseIds = standings.Select(s => s.HorseId!.Value).ToList();

        var top3Counts = await (
            from r in context.Set<RaceResult>().AsNoTracking()
            join race in context.Races.AsNoTracking() on r.RaceId equals race.Id
            where race.TournamentId == tournamentId
                  && r.Status == ResultStatus.Published
                  && r.FinishPosition != null && r.FinishPosition <= 3
                  && horseIds.Contains(r.HorseId)
            group r by r.HorseId into g
            select new { HorseId = g.Key, Count = g.Count() }
        ).ToDictionaryAsync(x => x.HorseId, x => x.Count, cancellationToken);

        var totalPrizes = await context.Set<Prize>().AsNoTracking()
            .Where(p => p.TournamentId == tournamentId && horseIds.Contains(p.HorseId))
            .GroupBy(p => p.HorseId)
            .Select(g => new { HorseId = g.Key, Total = g.Sum(x => x.Amount) })
            .ToDictionaryAsync(x => x.HorseId, x => x.Total, cancellationToken);

        var ordered = standings
            .Select(s => new
            {
                Standing = s,
                Top3 = top3Counts.TryGetValue(s.HorseId!.Value, out var t3) ? t3 : 0,
                Prize = totalPrizes.TryGetValue(s.HorseId!.Value, out var pr) ? pr : 0m
            })
            .OrderByDescending(x => x.Standing.Points)
            .ThenByDescending(x => x.Standing.Wins)
            .ThenByDescending(x => x.Top3)
            .ThenBy(x => x.Standing.HorseId)
            .ToList();

        return ordered.Select((x, i) => new TournamentStandingRowDto(
            i + 1, x.Standing.HorseId!.Value, x.Standing.Points, x.Standing.Wins, x.Top3, x.Prize, x.Standing.UpdatedAtUtc
        )).ToList();
    }

    public async Task<HorseResultsDto> GetHorseResultsAsync(
        Guid horseId, Guid? tournamentId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var joined =
            from r in context.Set<RaceResult>().AsNoTracking()
            join race in context.Races.AsNoTracking() on r.RaceId equals race.Id
            where r.HorseId == horseId && r.Status == ResultStatus.Published
            select new { Result = r, Race = race };

        if (tournamentId is { } tid)
            joined = joined.Where(x => x.Race.TournamentId == tid);

        var totalCount = await joined.CountAsync(cancellationToken);

        var page = await joined
            .OrderByDescending(x => x.Race.ScheduledStart)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var pageEntryIds = page.Select(x => x.Result.RaceEntryId).ToList();
        var prizesByEntryForPage = await context.Set<Prize>().AsNoTracking()
            .Where(p => p.RaceEntryId != null && pageEntryIds.Contains(p.RaceEntryId!.Value))
            .ToDictionaryAsync(p => p.RaceEntryId!.Value, p => p.Amount, cancellationToken);

        var rows = page.Select(x => new HorseResultRowDto(
            x.Race.TournamentId,
            x.Race.Id,
            x.Result.FinishPosition,
            x.Result.FinishTimeMs,
            PointsFor(x.Result.FinishPosition),
            prizesByEntryForPage.TryGetValue(x.Result.RaceEntryId, out var amount) ? amount : 0m,
            (short)x.Result.Status,
            x.Result.PublishedAtUtc
        )).ToList();

        // Summary aggregates across ALL published results for this horse (scoped by tournamentId if given),
        // not just the current page.
        var allResults = await joined.ToListAsync(cancellationToken);
        var allEntryIds = allResults.Select(x => x.Result.RaceEntryId).ToList();
        var totalPrize = await context.Set<Prize>().AsNoTracking()
            .Where(p => p.RaceEntryId != null && allEntryIds.Contains(p.RaceEntryId!.Value))
            .SumAsync(p => (decimal?)p.Amount, cancellationToken) ?? 0m;

        var summary = new HorseResultsSummaryDto(
            allResults.Count,
            allResults.Count(x => x.Result.FinishPosition == 1),
            allResults.Count(x => x.Result.FinishPosition is >= 1 and <= 3),
            allResults.Sum(x => PointsFor(x.Result.FinishPosition)),
            totalPrize);

        TournamentStandingRowDto? standingRow = null;
        if (tournamentId is { } tidForStanding)
        {
            var standings = await GetTournamentStandingsAsync(tidForStanding, cancellationToken);
            standingRow = standings.FirstOrDefault(s => s.HorseId == horseId);
        }

        return new HorseResultsDto(horseId, summary, rows, pageNumber, pageSize, totalCount, standingRow);
    }

    public async Task<JockeyPerformanceDto> GetJockeyPerformanceAsync(
        Guid jockeyId, Guid? tournamentId, CancellationToken cancellationToken = default)
    {
        var joined =
            from r in context.Set<RaceResult>().AsNoTracking()
            join race in context.Races.AsNoTracking() on r.RaceId equals race.Id
            where r.JockeyId == jockeyId && r.Status == ResultStatus.Published
            select new { Result = r, Race = race };

        if (tournamentId is { } tid)
            joined = joined.Where(x => x.Race.TournamentId == tid);

        var results = await joined.OrderByDescending(x => x.Race.ScheduledStart).ToListAsync(cancellationToken);

        var totalRaces = results.Count;
        var wins = results.Count(x => x.Result.FinishPosition == 1);
        var top3 = results.Count(x => x.Result.FinishPosition is >= 1 and <= 3);
        var totalPoints = results.Sum(x => PointsFor(x.Result.FinishPosition));
        var validRanks = results.Where(x => x.Result.FinishPosition.HasValue).Select(x => x.Result.FinishPosition!.Value).ToList();
        var averageRank = validRanks.Count > 0 ? validRanks.Average() : 0d;
        var winRate = totalRaces > 0 ? (double)wins / totalRaces : 0d;

        var entryIds = results.Select(x => x.Result.RaceEntryId).ToList();
        var prizesByEntry = await context.Set<Prize>().AsNoTracking()
            .Where(p => p.RaceEntryId != null && entryIds.Contains(p.RaceEntryId!.Value))
            .ToDictionaryAsync(p => p.RaceEntryId!.Value, p => p.Amount, cancellationToken);
        var totalPrize = prizesByEntry.Values.Sum();

        var recent = results.Take(10).Select(x => new HorseResultRowDto(
            x.Race.TournamentId, x.Race.Id, x.Result.FinishPosition, x.Result.FinishTimeMs,
            PointsFor(x.Result.FinishPosition),
            prizesByEntry.TryGetValue(x.Result.RaceEntryId, out var amount) ? amount : 0m,
            (short)x.Result.Status, x.Result.PublishedAtUtc
        )).ToList();

        int? tournamentRank = null;
        if (tournamentId is { } tidForRank)
        {
            // TournamentStanding is keyed by Horse, not Jockey (see design note) - jockey ranking within a
            // tournament is computed live from that jockey's own published results instead.
            var jockeyPointsInTournament = await (
                from r in context.Set<RaceResult>().AsNoTracking()
                join race in context.Races.AsNoTracking() on r.RaceId equals race.Id
                where race.TournamentId == tidForRank && r.Status == ResultStatus.Published && r.JockeyId != null
                select new { r.JockeyId, r.FinishPosition }
            ).ToListAsync(cancellationToken);

            var byJockey = jockeyPointsInTournament
                .GroupBy(x => x.JockeyId!.Value)
                .Select(g => new { JockeyId = g.Key, Points = g.Sum(x => PointsFor(x.FinishPosition)) })
                .OrderByDescending(x => x.Points)
                .ThenBy(x => x.JockeyId)
                .ToList();

            var idx = byJockey.FindIndex(x => x.JockeyId == jockeyId);
            tournamentRank = idx >= 0 ? idx + 1 : null;
        }

        return new JockeyPerformanceDto(
            jockeyId, totalRaces, wins, top3, totalPoints, averageRank, winRate, totalPrize, recent, tournamentRank);
    }
}
