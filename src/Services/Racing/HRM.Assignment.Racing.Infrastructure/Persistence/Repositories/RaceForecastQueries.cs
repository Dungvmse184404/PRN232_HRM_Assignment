using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

/// <summary>
/// Gathers the AI-forecast input for a race in one read: the active field, each horse's
/// season history (this tournament, Published results only) and each jockey's overall form.
/// Points mirror the ranking scheme used elsewhere (1st=3, 2nd=2, 3rd=1) - see ResultQueries.
/// </summary>
public sealed class RaceForecastQueries(RacingDbContext context) : IRaceForecastQueries
{
    private readonly record struct JockeyResultRow(Guid JockeyId, int? FinishPosition);

    private static int PointsFor(int? finishPosition) => finishPosition switch
    {
        1 => 3,
        2 => 2,
        3 => 1,
        _ => 0
    };

    public async Task<RaceForecastDataDto?> GetRaceForecastDataAsync(
        Guid raceId, CancellationToken cancellationToken = default)
    {
        var race = await context.Races.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == raceId, cancellationToken);
        if (race is null) return null;

        var trackName = await context.Tracks.AsNoTracking()
            .Where(t => t.Id == race.TrackId)
            .Select(t => t.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        // The field: active entries that are approved or confirmed to run.
        var entries = await context.RaceEntries.AsNoTracking()
            .Where(e => e.RaceId == raceId
                        && e.IsActive
                        && (e.Status == EntryStatus.Approved || e.Status == EntryStatus.Confirmed))
            .Select(e => new { e.HorseId, e.JockeyId, e.LaneNo })
            .ToListAsync(cancellationToken);

        if (entries.Count == 0)
            return new RaceForecastDataDto(
                race.Id, race.Name, trackName, race.DistanceM, race.ScheduledStart,
                Array.Empty<HorseForecastInputDto>());

        var horseIds = entries.Select(e => e.HorseId).Distinct().ToList();
        var jockeyIds = entries.Where(e => e.JockeyId.HasValue)
            .Select(e => e.JockeyId!.Value).Distinct().ToList();

        // Season history for these horses, scoped to THIS race's tournament, Published only.
        var seasonRows = await (
            from r in context.RaceResults.AsNoTracking()
            join ra in context.Races.AsNoTracking() on r.RaceId equals ra.Id
            where ra.TournamentId == race.TournamentId
                  && r.Status == ResultStatus.Published
                  && horseIds.Contains(r.HorseId)
            select new { r.HorseId, r.FinishPosition }
        ).ToListAsync(cancellationToken);

        var seasonByHorse = seasonRows
            .GroupBy(x => x.HorseId)
            .ToDictionary(g => g.Key, g => new
            {
                Races = g.Count(),
                Wins = g.Count(x => x.FinishPosition == 1),
                Top3 = g.Count(x => x.FinishPosition is > 0 and <= 3),
                Points = g.Sum(x => PointsFor(x.FinishPosition))
            });

        // Jockey form: overall Published results (FR-32 style), not tournament-scoped.
        var jockeyRows = jockeyIds.Count == 0
            ? new List<JockeyResultRow>()
            : await (
                from r in context.RaceResults.AsNoTracking()
                where r.Status == ResultStatus.Published
                      && r.JockeyId != null
                      && jockeyIds.Contains(r.JockeyId!.Value)
                select new JockeyResultRow(r.JockeyId!.Value, r.FinishPosition)
            ).ToListAsync(cancellationToken);

        var jockeyForm = jockeyRows
            .GroupBy(x => x.JockeyId)
            .ToDictionary(g => g.Key, g =>
            {
                var total = g.Count();
                var wins = g.Count(x => x.FinishPosition == 1);
                var ranked = g.Where(x => x.FinishPosition is > 0).Select(x => x.FinishPosition!.Value).ToList();
                return (
                    WinRate: total > 0 ? (double)wins / total : 0d,
                    AvgRank: ranked.Count > 0 ? ranked.Average() : 0d);
            });

        var jockeyNames = jockeyIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await context.Jockeys.AsNoTracking()
                .Where(j => jockeyIds.Contains(j.Id))
                .ToDictionaryAsync(j => j.Id, j => j.FullName, cancellationToken);

        var horses = entries.Select(e =>
        {
            var s = seasonByHorse.TryGetValue(e.HorseId, out var sv)
                ? sv
                : new { Races = 0, Wins = 0, Top3 = 0, Points = 0 };
            var jf = e.JockeyId is { } jid && jockeyForm.TryGetValue(jid, out var jv)
                ? jv
                : (WinRate: 0d, AvgRank: 0d);
            var jockeyName = e.JockeyId is { } jn && jockeyNames.TryGetValue(jn, out var name) ? name : null;

            return new HorseForecastInputDto(
                e.HorseId,
                HorseName: null, // enriched by the gRPC service via Horse lookup (best-effort)
                e.JockeyId,
                jockeyName,
                e.LaneNo,
                s.Races,
                s.Wins,
                s.Top3,
                s.Points,
                jf.WinRate,
                jf.AvgRank);
        }).ToList();

        return new RaceForecastDataDto(
            race.Id, race.Name, trackName, race.DistanceM, race.ScheduledStart, horses);
    }
}
