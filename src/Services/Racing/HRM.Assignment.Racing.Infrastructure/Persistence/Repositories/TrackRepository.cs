using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Tracks;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class TrackRepository(RacingDbContext context) : ITrackRepository
{
    public Task<List<Track>> GetAllAsync(CancellationToken cancellationToken = default) =>
        context.Tracks.AsNoTracking().OrderBy(t => t.Name).ToListAsync(cancellationToken);

    public Task<Track?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Tracks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public void Add(Track track) => context.Tracks.Add(track);
}
