using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Infrastructure.Persistence;
using HRM.Assignment.Racing.Infrastructure.Persistence.Repositories;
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
        services.AddEventBus(configuration);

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

        // Publish-only for now (no Application/CQRS layer yet to host consumers).
        // Add configureConsumers when Racing needs to react to UserRegistered/HorseDeleted (ADR-0005).
        services.AddEventBus(configuration);

        return services;
    }
}
