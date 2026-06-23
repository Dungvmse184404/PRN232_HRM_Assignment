using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Horse.Domain.Horses.Events;

/// <summary>
/// Raised when a horse is soft-deleted (ADR-0004). Racing reacts to the
/// integration counterpart by cascading <c>is_active = false</c> to the
/// related race_entries / results / invitations.
/// </summary>
public sealed record HorseDeletedDomainEvent(Guid HorseId, Guid OwnerUserId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
