using HRM.Assignment.Racing.Domain.Tracks;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface ITrackRepository
{
    Task<Track?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
