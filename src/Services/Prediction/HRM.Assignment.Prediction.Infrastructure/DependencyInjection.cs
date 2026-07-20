using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.Prediction.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Prediction.Infrastructure;

/// <summary>Composition root for the Infrastructure layer of the Prediction service (EF Core DbContext).</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PredictionDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        // Publish-only for now (no Application/CQRS layer yet to host consumers).
        services.AddEventBus(configuration);

        return services;
    }
}
