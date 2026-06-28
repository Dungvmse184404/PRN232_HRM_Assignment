using HRM.Assignment.Racing.Domain.Entries;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IJockeyInvitationRepository
{
    Task<JockeyInvitation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lấy invitation còn active (Pending/Accepted) cho 1 ngựa trong 1 cuộc đua.</summary>
    Task<JockeyInvitation?> GetActiveInvitationAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default);

    void Add(JockeyInvitation invitation);
}
