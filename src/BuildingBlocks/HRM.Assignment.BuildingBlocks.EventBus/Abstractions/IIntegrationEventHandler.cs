using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;

namespace HRM.Assignment.BuildingBlocks.EventBus.Abstractions;

/// <summary>
/// Handles an integration event consumed from the message bus.
/// A consuming service implements one per event type it subscribes to.
/// </summary>
public interface IIntegrationEventHandler<in TEvent>
    where TEvent : IntegrationEvent
{
    Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken = default);
}
