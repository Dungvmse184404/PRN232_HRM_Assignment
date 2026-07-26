using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class JockeyInvitationQueries(RacingDbContext context) : IJockeyInvitationQueries
{
    public async Task<PagedResult<JockeyInvitationDto>> GetInvitationsAsync(
        Guid? raceId,
        Guid? jockeyId,
        Guid? horseId,
        Guid? ownerUserId,
        InvitationStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.JockeyInvitations.AsNoTracking()
            .Where(i => i.IsActive);

        if (raceId is { } rid) query = query.Where(i => i.RaceId == rid);
        if (jockeyId is { } jid) query = query.Where(i => i.JockeyId == jid);
        if (horseId is { } hid) query = query.Where(i => i.HorseId == hid);
        if (ownerUserId is { } oid) query = query.Where(i => i.OwnerUserId == oid);
        if (status is { } s) query = query.Where(i => i.Status == s);

        var totalCount = await query.CountAsync(cancellationToken);

        var invitations = await query
            .OrderByDescending(i => i.InvitedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = invitations.Select(inv =>
        {
            var race = context.Races.Where(r => r.Id == inv.RaceId)
                .Select(r => new { r.Name, r.ScheduledStart, r.TournamentId }).FirstOrDefault();
            var jockeyName = context.Jockeys.Where(j => j.Id == inv.JockeyId).Select(j => j.FullName).FirstOrDefault() ?? "";
            var tournamentName = race is null ? "" :
                context.Tournaments.Where(t => t.Id == race.TournamentId).Select(t => t.Name).FirstOrDefault() ?? "";
            return JockeyInvitationDto.From(
                inv, race?.Name ?? "", jockeyName, race?.ScheduledStart ?? default,
                race?.TournamentId ?? default, tournamentName);
        }).ToList();

        return PagedResult<JockeyInvitationDto>.Create(items, pageNumber, pageSize, totalCount);
    }

    public async Task<JockeyInvitationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var inv = await context.JockeyInvitations.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id && i.IsActive, cancellationToken);

        if (inv is null) return null;

        var race = await context.Races.Where(r => r.Id == inv.RaceId).Select(r => new { r.Name, r.ScheduledStart }).FirstOrDefaultAsync(cancellationToken);
        var jockeyName = await context.Jockeys.Where(j => j.Id == inv.JockeyId).Select(j => j.FullName).FirstOrDefaultAsync(cancellationToken) ?? "";

        return JockeyInvitationDto.From(inv, race?.Name ?? "", jockeyName, race?.ScheduledStart ?? default);
    }
}
