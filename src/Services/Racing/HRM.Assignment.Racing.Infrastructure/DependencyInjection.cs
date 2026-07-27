using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Horse;
using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Identity;
using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Infrastructure.Grpc;
using HRM.Assignment.Racing.Infrastructure.Messaging.Consumers;
using HRM.Assignment.Racing.Infrastructure.Persistence;
using HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Racing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RacingDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<RacingDbContext>());

        services.AddScoped<DomainEventDispatcher>();
        services.AddEventBus(configuration, x =>
        {
            x.AddConsumer<HorseRegisteredConsumer>();
            x.AddConsumer<HorseDeletedConsumer>();
            x.AddConsumer<UserRegisteredConsumer, RacingUserRegisteredConsumerDefinition>();
            x.AddConsumer<UserRoleAssignedConsumer, RacingUserRoleAssignedConsumerDefinition>();
        });

        services.AddScoped<ITournamentRepository, TournamentRepository>();
        services.AddScoped<ITournamentQueries, TournamentQueries>();

        services.AddScoped<IRaceRepository, RaceRepository>();
        services.AddScoped<IRaceQueries, RaceQueries>();

        services.AddScoped<IRaceEntryRepository, RaceEntryRepository>();
        services.AddScoped<IRaceEntryQueries, RaceEntryQueries>();

        services.AddScoped<IJockeyRepository, JockeyRepository>();
        services.AddScoped<IJockeyQueries, JockeyQueries>();

        services.AddScoped<IJockeyInvitationRepository, JockeyInvitationRepository>();
        services.AddScoped<IJockeyInvitationQueries, JockeyInvitationQueries>();

        services.AddScoped<ITrackRepository, TrackRepository>();

        services.AddScoped<IOfficiatingRepository, OfficiatingRepository>();
        services.AddScoped<IOfficiatingQueries, OfficiatingQueries>();

        services.AddScoped<IResultRepository, ResultRepository>();
        services.AddScoped<IResultQueries, ResultQueries>();

        services.AddScoped<IRaceForecastQueries, RaceForecastQueries>();

        // Synchronous gRPC calls for cross-service read enrichment (ADR-0006).
        var horseGrpcUrl = configuration["Grpc:HorseLookupUrl"] ?? "http://localhost:6003";
        services.AddGrpcClient<HorseLookup.HorseLookupClient>(o => o.Address = new Uri(horseGrpcUrl));
        services.AddScoped<IHorseLookupClient, GrpcHorseLookupClient>();

        var identityGrpcUrl = configuration["Grpc:IdentityUserLookupUrl"] ?? "http://localhost:6001";
        services.AddGrpcClient<UserLookup.UserLookupClient>(o => o.Address = new Uri(identityGrpcUrl));
        services.AddScoped<IUserLookupClient, GrpcUserLookupClient>();

        return services;
    }
}

internal sealed class RacingUserRegisteredConsumerDefinition
    : ConsumerDefinition<UserRegisteredConsumer>
{
    public RacingUserRegisteredConsumerDefinition()
    {
        EndpointName = "racing-user-registered";
    }
}

internal sealed class RacingUserRoleAssignedConsumerDefinition
    : ConsumerDefinition<UserRoleAssignedConsumer>
{
    public RacingUserRoleAssignedConsumerDefinition()
    {
        EndpointName = "racing-user-role-assigned";
    }
}
