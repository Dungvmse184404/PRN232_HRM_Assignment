namespace HRM.Assignment.BuildingBlocks.Domain.Abstractions;

/// <summary>
/// An <see cref="AggregateRoot{TId}"/> that also keeps audit timestamps.
/// <see cref="CreatedAtUtc"/> is stamped on construction; call
/// <see cref="MarkUpdated"/> from mutating methods to bump
/// <see cref="UpdatedAtUtc"/>. Base for aggregates like User, Horse,
/// Tournament, Race, ...
/// </summary>
public abstract class AuditableAggregateRoot<TId> : AggregateRoot<TId>, IAuditableEntity
    where TId : notnull
{
    public DateTime CreatedAtUtc { get; protected set; }
    public DateTime? UpdatedAtUtc { get; protected set; }

    protected AuditableAggregateRoot(TId id) : base(id) => CreatedAtUtc = DateTime.UtcNow;

    // Required by EF Core (leaves CreatedAtUtc to be set from the database).
    protected AuditableAggregateRoot() { }

    /// <summary>Records that the aggregate changed (sets <see cref="UpdatedAtUtc"/>).</summary>
    protected void MarkUpdated() => UpdatedAtUtc = DateTime.UtcNow;
}
