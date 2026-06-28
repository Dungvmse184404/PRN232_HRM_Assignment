using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;

internal sealed class JockeyInvitationRepository(RacingDbContext context) : IJockeyInvitationRepository
{
    public Task<JockeyInvitation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.JockeyInvitations.FirstOrDefaultAsync(i => i.Id == id && i.IsActive, cancellationToken);

    public Task<JockeyInvitation?> GetActiveInvitationAsync(Guid raceId, Guid horseId, CancellationToken cancellationToken = default) =>
        context.JockeyInvitations.FirstOrDefaultAsync(i =>
            i.RaceId == raceId &&
            i.HorseId == horseId &&
            i.IsActive &&
            (i.Status == InvitationStatus.Pending || i.Status == InvitationStatus.Accepted),
            cancellationToken);

    public void Add(JockeyInvitation invitation) => context.JockeyInvitations.Add(invitation);
}
