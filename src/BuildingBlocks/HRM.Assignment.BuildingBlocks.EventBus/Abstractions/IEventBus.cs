using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;

namespace HRM.Assignment.BuildingBlocks.EventBus.Abstractions;

/// <summary>
/// Abstraction over the message broker (RabbitMQ, Azure Service Bus,
/// Kafka, ...). Services publish integration events through this and never
/// depend on a concrete broker. Provide the implementation in
/// Infrastructure (e.g. a thin wrapper over MassTransit).
/// </summary>
public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent;
}
