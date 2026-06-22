using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Domain.Users.Events;

/// <summary>
/// Raised when a new account is created. Infrastructure translates this
/// into a <c>UserRegisteredIntegrationEvent</c> on Kafka so Racing can
/// create a <c>jockeys</c> row when the user has the Jockey role.
/// </summary>
public sealed record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    string FullName,
    Role Roles) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
