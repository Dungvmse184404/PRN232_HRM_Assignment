using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Racing;
using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using HRM.Assignment.Racing.Domain.Races.Events;

namespace HRM.Assignment.Racing.Infrastructure.Persistence;

/// <summary>
/// Translates Racing domain events into public integration events and
/// publishes them on the bus after the unit of work commits.
/// </summary>
public sealed class DomainEventDispatcher(IEventBus eventBus)
{
    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in domainEvents)
        {
            switch (domainEvent)
            {
                case RaceResultPublishedDomainEvent e:
                    await eventBus.PublishAsync(new RaceResultPublishedIntegrationEvent
                    {
                        RaceId = e.RaceId,
                        WinnerHorseId = e.WinnerHorseId
                    }, cancellationToken);
                    break;
            }
        }
    }
}
