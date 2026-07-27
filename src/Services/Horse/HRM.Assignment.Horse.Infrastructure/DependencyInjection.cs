using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Identity;
using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Domain.Horses;
using HRM.Assignment.Horse.Infrastructure.Grpc;
using HRM.Assignment.Horse.Infrastructure.Messaging.Consumers;
using HRM.Assignment.Horse.Infrastructure.Persistence;
using HRM.Assignment.Horse.Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Horse.Infrastructure;

/// <summary>
/// Composition root for the Infrastructure layer of the Horse service:
/// the DbContext, repositories, the message bus and the gRPC client to Identity.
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

        services.AddEventBus(configuration, x =>
            x.AddConsumer<UserRegisteredConsumer, HorseUserRegisteredConsumerDefinition>());

        // Synchronous gRPC call to Identity - see BuildingBlocks.Contracts/Grpc/Identity/user_lookup.proto.
        var identityGrpcUrl = configuration["Grpc:IdentityUserLookupUrl"] ?? "http://localhost:6001";
        services.AddGrpcClient<UserLookup.UserLookupClient>(o => o.Address = new Uri(identityGrpcUrl));
        services.AddScoped<IUserLookupClient, GrpcUserLookupClient>();

        return services;
    }
}

internal sealed class HorseUserRegisteredConsumerDefinition
    : ConsumerDefinition<UserRegisteredConsumer>
{
    public HorseUserRegisteredConsumerDefinition()
    {
        EndpointName = "horse-user-registered";
    }
}
