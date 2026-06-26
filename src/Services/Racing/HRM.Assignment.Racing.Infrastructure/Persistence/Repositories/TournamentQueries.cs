using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using TournamentEntity = HRM.Assignment.Racing.Domain.Tournaments.Tournament;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class TournamentQueries(RacingDbContext context) : ITournamentQueries
{
    public async Task<PagedResult<TournamentDto>> GetTournamentsAsync(
        string? search,
        TournamentStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TournamentEntity> query = context.Tournaments.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(t => EF.Functions.ILike(t.Name, pattern));
        }

        if (status is { } s)
            query = query.Where(t => t.Status == s);

        var totalCount = await query.CountAsync(cancellationToken);

        var tournaments = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = tournaments.Select(TournamentDto.FromTournament).ToList();
        return PagedResult<TournamentDto>.Create(items, pageNumber, pageSize, totalCount);
    }

    public async Task<TournamentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var t = await context.Tournaments.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return t is null ? null : TournamentDto.FromTournament(t);
    }
}
