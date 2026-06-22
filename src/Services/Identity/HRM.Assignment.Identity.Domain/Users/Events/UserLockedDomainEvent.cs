using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Identity.Domain.Users.Events;

/// <summary>
/// Raised when an admin locks an account (FR-04). Other services use the
/// integration counterpart to disable the user's data.
/// </summary>
public sealed record UserLockedDomainEvent(Guid UserId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
