using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using RaceEntity = HRM.Assignment.Racing.Domain.Races.Race;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class RaceQueries(RacingDbContext context) : IRaceQueries
{
    public async Task<PagedResult<RaceDto>> GetRacesAsync(
        Guid? tournamentId,
        string? search,
        RaceStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<RaceEntity> query = context.Races.AsNoTracking()
            .Include(r => r.Rounds);

        if (tournamentId is { } tid)
            query = query.Where(r => r.TournamentId == tid);

        if (!string.IsNullOrWhiteSpace(search))
        {
            // Khớp theo tên cuộc đua HOẶC tên giải đấu (join qua Tournaments cùng DB - Racing sở hữu cả 2 bảng).
            var pattern = $"%{search.Trim()}%";
            query = query.Where(r =>
                EF.Functions.ILike(r.Name, pattern) ||
                context.Tournaments.Any(t => t.Id == r.TournamentId && EF.Functions.ILike(t.Name, pattern)));
        }

        if (status is { } s)
            query = query.Where(r => r.Status == s);

        var totalCount = await query.CountAsync(cancellationToken);

        var races = await query
            .OrderBy(r => r.ScheduledStart)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = races.Select(r =>
        {
            var entryCount = context.RaceEntries.Count(e => e.RaceId == r.Id && e.IsActive);
            var tournamentName = context.Tournaments.Where(t => t.Id == r.TournamentId).Select(t => t.Name).FirstOrDefault() ?? "";
            var trackName = context.Tracks.Where(t => t.Id == r.TrackId).Select(t => t.Name).FirstOrDefault() ?? "";
            return new RaceDto(
                r.Id, r.TournamentId, tournamentName, r.TrackId, trackName,
                r.Name, r.ScheduledStart, r.ScheduledEnd, r.DistanceM, r.MaxHorses,
                entryCount, r.RegistrationDeadline, (short)r.Status, r.Status.ToString(), r.CreatedAtUtc,
                r.Rounds.Select(RaceRoundDto.FromRound).ToArray());
        }).ToList();

        return PagedResult<RaceDto>.Create(items, pageNumber, pageSize, totalCount);
    }

    public async Task<RaceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var r = await context.Races.AsNoTracking()
            .Include(x => x.Rounds)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (r is null) return null;

        var entryCount = await context.RaceEntries.CountAsync(e => e.RaceId == r.Id && e.IsActive, cancellationToken);
        var tournamentName = await context.Tournaments.Where(t => t.Id == r.TournamentId).Select(t => t.Name).FirstOrDefaultAsync(cancellationToken) ?? "";
        var trackName = await context.Tracks.Where(t => t.Id == r.TrackId).Select(t => t.Name).FirstOrDefaultAsync(cancellationToken) ?? "";

        return new RaceDto(
            r.Id, r.TournamentId, tournamentName, r.TrackId, trackName,
            r.Name, r.ScheduledStart, r.ScheduledEnd, r.DistanceM, r.MaxHorses,
            entryCount, r.RegistrationDeadline, (short)r.Status, r.Status.ToString(), r.CreatedAtUtc,
            r.Rounds.Select(RaceRoundDto.FromRound).ToArray());
    }
}
