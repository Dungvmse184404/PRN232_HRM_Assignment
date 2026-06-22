using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Domain.Users.Events;

/// <summary>
/// Raised when an admin changes a user's roles (FR-05). Carries the full
/// resulting bitmask so subscribers (e.g. Racing) can react to a newly
/// granted Jockey/Referee role.
/// </summary>
public sealed record UserRoleAssignedDomainEvent(Guid UserId, Role Roles) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
