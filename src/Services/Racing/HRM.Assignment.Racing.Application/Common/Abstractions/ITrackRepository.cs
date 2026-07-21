using HRM.Assignment.Racing.Domain.Tracks;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface ITrackRepository
{
    Task<List<Track>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Track?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Add(Track track);
}
