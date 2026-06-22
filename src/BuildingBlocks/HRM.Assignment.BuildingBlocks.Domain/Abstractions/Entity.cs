namespace HRM.Assignment.BuildingBlocks.Domain.Abstractions;

/// <summary>
/// Base class for entities with a strongly-typed identifier.
/// </summary>
public abstract class Entity<TId>
    where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    protected Entity(TId id) => Id = id;

    // Required by EF Core.
    protected Entity() { }
}
