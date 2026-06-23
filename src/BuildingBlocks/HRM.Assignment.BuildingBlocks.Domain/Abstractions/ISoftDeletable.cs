namespace HRM.Assignment.BuildingBlocks.Domain.Abstractions;

/// <summary>
/// Marks an entity that is soft-deleted via <c>is_active = false</c>
/// instead of a hard delete (ADR-0004). Lets persistence apply a uniform
/// query filter and lets cross-cutting logic treat deletion generically.
/// </summary>
public interface ISoftDeletable
{
    bool IsActive { get; }
}
