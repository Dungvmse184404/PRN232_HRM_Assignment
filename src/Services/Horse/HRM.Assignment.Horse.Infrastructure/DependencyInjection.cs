using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Domain.Horses;
using HRM.Assignment.Horse.Infrastructure.Messaging;
using HRM.Assignment.Horse.Infrastructure.Messaging.Consumers;
using HRM.Assignment.Horse.Infrastructure.Persistence;
using HRM.Assignment.Horse.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Horse.Infrastructure;

/// <summary>
/// Composition root for the Infrastructure layer of the Horse service:
/// the DbContext, repositories and the message bus.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HorseDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<HorseDbContext>());

        services.AddScoped<DomainEventDispatcher>();
        services.AddScoped<IHorseRepository, HorseRepository>();
        services.AddScoped<IHorseQueries, HorseQueries>();

        services.AddEventBus(configuration, x => x.AddConsumer<UserRegisteredConsumer>());

        return services;
    }
}
