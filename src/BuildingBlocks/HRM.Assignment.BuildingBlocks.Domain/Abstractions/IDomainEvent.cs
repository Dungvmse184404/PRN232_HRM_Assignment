namespace HRM.Assignment.BuildingBlocks.Domain.Abstractions;

/// <summary>
/// Marker for an in-process domain event raised by an aggregate.
/// If you adopt MediatR later, make this inherit <c>INotification</c>.
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
