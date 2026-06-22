using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Identity.Infrastructure.Messaging;

/// <summary>
/// Placeholder <see cref="IEventBus"/> that only logs published events.
/// Swap for a real Kafka implementation (e.g. a thin MassTransit wrapper)
/// once the broker is wired up — see README "Việc cần làm tiếp".
/// </summary>
internal sealed class LoggingEventBus(ILogger<LoggingEventBus> logger) : IEventBus
{
    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        logger.LogInformation(
            "Integration event published: {EventType} {@Event}",
            typeof(TEvent).Name,
            integrationEvent);
        return Task.CompletedTask;
    }
}
