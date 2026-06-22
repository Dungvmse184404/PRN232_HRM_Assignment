namespace HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;

/// <summary>
/// Published when a new account registers (Active immediately). If
/// <see cref="Roles"/> includes the Jockey bit, Racing creates a
/// <c>jockeys</c> row. <see cref="Roles"/> is the raw bitmask value of the
/// Identity <c>Role</c> [Flags] enum.
/// </summary>
public sealed record UserRegisteredIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = default!;
    public string FullName { get; init; } = default!;
    public int Roles { get; init; }
}
