using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Horse;
using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using HRM.Assignment.Horse.Domain.Horses.Events;

namespace HRM.Assignment.Horse.Infrastructure.Persistence;

/// <summary>
/// Translates Horse domain events into public integration events and
/// publishes them on the bus (Kafka) after the unit of work commits.
/// </summary>
public sealed class DomainEventDispatcher(IEventBus eventBus)
{
    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in domainEvents)
        {
            switch (domainEvent)
            {
                case HorseRegisteredDomainEvent e:
                    await eventBus.PublishAsync(new HorseRegisteredIntegrationEvent
                    {
                        HorseId = e.HorseId,
                        OwnerUserId = e.OwnerUserId,
                        Name = e.Name
                    }, cancellationToken);
                    break;

                case HorseDeletedDomainEvent e:
                    await eventBus.PublishAsync(new HorseDeletedIntegrationEvent
                    {
                        HorseId = e.HorseId,
                        OwnerUserId = e.OwnerUserId
                    }, cancellationToken);
                    break;
            }
        }
    }
}
