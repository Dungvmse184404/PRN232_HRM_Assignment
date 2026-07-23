using HRM.Assignment.BuildingBlocks.Contracts.IntegrationEvents;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HRM.Assignment.Racing.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> build the context for migrations without booting the whole API host.
/// Reads the connection string from <c>HRM.Assignment.Racing.API/appsettings*.json</c> so it
/// never drifts from what the running app actually uses - do NOT hardcode a connection string here.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<RacingDbContext>
{
    public RacingDbContext CreateDbContext(string[] args)
    {
        // AppContext.BaseDirectory = .../Services/Racing/HRM.Assignment.Racing.Infrastructure/bin/<Config>/net8.0/
        // Go up 4 levels to reach Services/Racing/, then into the API project's appsettings.
        var serviceRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var apiDir = Path.Combine(serviceRoot, "HRM.Assignment.Racing.API");

        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(apiDir, "appsettings.json"), optional: true)
            .AddJsonFile(Path.Combine(apiDir, "appsettings.Development.json"), optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                $"Không đọc được ConnectionStrings:Default từ '{apiDir}/appsettings.json'. " +
                "Hãy build HRM.Assignment.Racing.API trước, hoặc kiểm tra lại appsettings.json có key này không.");

        var options = new DbContextOptionsBuilder<RacingDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new RacingDbContext(options, new DomainEventDispatcher(new NoOpEventBus()));
    }

    private sealed class NoOpEventBus : IEventBus
    {
        public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
            where TEvent : IntegrationEvent => Task.CompletedTask;
    }
}
