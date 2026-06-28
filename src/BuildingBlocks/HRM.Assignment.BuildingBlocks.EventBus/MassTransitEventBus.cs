using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using MassTransit;

namespace HRM.Assignment.BuildingBlocks.EventBus;

/// <summary>IEventBus thật: publish integration event qua MassTransit.</summary>
internal sealed class MassTransitEventBus(IPublishEndpoint publishEndpoint) : IEventBus
{
    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
        => publishEndpoint.Publish(integrationEvent, cancellationToken);
}
