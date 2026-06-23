namespace HRM.Assignment.BuildingBlocks.Domain.Abstractions;

/// <summary>
/// Carries the audit timestamps every table keeps (design convention:
/// <c>created_at</c> NOT NULL, <c>updated_at</c> NULL). Implemented by
/// <see cref="AuditableAggregateRoot{TId}"/>.
/// </summary>
public interface IAuditableEntity
{
    DateTime CreatedAtUtc { get; }
    DateTime? UpdatedAtUtc { get; }
}
