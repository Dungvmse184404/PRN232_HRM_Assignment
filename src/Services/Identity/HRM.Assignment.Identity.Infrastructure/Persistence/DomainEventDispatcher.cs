using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents.Identity;
using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using HRM.Assignment.Identity.Domain.Users.Events;

namespace HRM.Assignment.Identity.Infrastructure.Persistence;

/// <summary>
/// Translates Identity domain events into public integration events and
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
                case UserRegisteredDomainEvent e:
                    await eventBus.PublishAsync(new UserRegisteredIntegrationEvent
                    {
                        UserId = e.UserId,
                        Email = e.Email,
                        FullName = e.FullName,
                        Roles = (int)e.Roles
                    }, cancellationToken);
                    break;

                case UserLockedDomainEvent e:
                    await eventBus.PublishAsync(new UserLockedIntegrationEvent
                    {
                        UserId = e.UserId
                    }, cancellationToken);
                    break;

                case UserRoleAssignedDomainEvent e:
                    await eventBus.PublishAsync(new UserRoleAssignedIntegrationEvent
                    {
                        UserId = e.UserId,
                        Roles = (int)e.Roles
                    }, cancellationToken);
                    break;
            }
        }
    }
}
