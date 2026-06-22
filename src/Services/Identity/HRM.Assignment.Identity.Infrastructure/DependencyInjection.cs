using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Identity.Infrastructure;

/// <summary>
/// Composition root for the Infrastructure layer of the Identity service.
/// Register the DbContext, repositories, the message-bus implementation and
/// external service clients here.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // TODO: services.AddDbContext<IdentityDbContext>(o => o.UseNpgsql(configuration.GetConnectionString("Default")));
        // TODO: register repositories and IEventBus implementation.
        return services;
    }
}
