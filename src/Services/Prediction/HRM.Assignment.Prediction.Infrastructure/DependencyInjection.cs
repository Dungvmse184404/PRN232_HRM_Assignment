using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Infrastructure.Persistence;
using HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Prediction.Infrastructure;

/// <summary>Composition root for the Infrastructure layer of the Prediction service (EF Core DbContext + repositories).</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PredictionDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PredictionDbContext>());

        services.AddScoped<IPredictionRepository, PredictionRepository>();
        services.AddScoped<IPredictionQueries, PredictionQueries>();

        services.AddScoped<IPredictionConfigRepository, PredictionConfigRepository>();
        services.AddScoped<IPredictionConfigQueries, PredictionConfigQueries>();

        services.AddScoped<IPredictionRewardRepository, PredictionRewardRepository>();
        services.AddScoped<IPredictionRewardQueries, PredictionRewardQueries>();

        // Publish-only for now (no consumers on the Prediction side yet).
        services.AddEventBus(configuration);

        return services;
    }
}
