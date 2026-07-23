namespace HRM.Assignment.BuildingBlocks.Domain.Abstractions;

/// <summary>
/// Base class for entities with a strongly-typed identifier.
/// Two entities are equal when they are the same type and share the same
/// (non-default) <see cref="Id"/> - identity equality, the DDD way.
/// Transient entities (default id) are equal only by reference.
/// </summary>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    protected Entity(TId id) => Id = id;

    // Required by EF Core.
    protected Entity() { }

    private bool IsTransient() => EqualityComparer<TId>.Default.Equals(Id, default!);

    public bool Equals(Entity<TId>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        if (IsTransient() || other.IsTransient()) return false;
        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => obj is Entity<TId> entity && Equals(entity);

    public override int GetHashCode() =>
        IsTransient() ? base.GetHashCode() : EqualityComparer<TId>.Default.GetHashCode(Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
        Equals(left, right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) =>
        !Equals(left, right);
}
