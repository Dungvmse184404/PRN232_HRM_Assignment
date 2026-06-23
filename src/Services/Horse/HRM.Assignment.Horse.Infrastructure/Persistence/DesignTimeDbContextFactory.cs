using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HRM.Assignment.Horse.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> build the context for migrations without booting
/// the whole API host (whose startup connects to the database).
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<HorseDbContext>
{
    public HorseDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<HorseDbContext>()
            .UseNpgsql("Host=localhost;Database=horse_db;Username=assignment;Password=assignment")
            .Options;

        return new HorseDbContext(options, new DomainEventDispatcher(new NoOpEventBus()));
    }

    private sealed class NoOpEventBus : IEventBus
    {
        public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
            where TEvent : IntegrationEvent => Task.CompletedTask;
    }
}
