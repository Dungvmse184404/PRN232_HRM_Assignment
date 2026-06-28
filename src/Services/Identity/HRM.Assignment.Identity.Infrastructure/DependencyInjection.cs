using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Domain.Users;
using HRM.Assignment.Identity.Infrastructure.Messaging;
using HRM.Assignment.Identity.Infrastructure.Persistence;
using HRM.Assignment.Identity.Infrastructure.Persistence.Repositories;
using HRM.Assignment.Identity.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Identity.Infrastructure;

/// <summary>
/// Composition root for the Infrastructure layer of the Identity service:
/// the DbContext, repositories, security services and the message bus.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<IdentityDbContext>());

        services.AddScoped<DomainEventDispatcher>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserQueries, UserQueries>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddEventBus(configuration);

        return services;
    }
}
