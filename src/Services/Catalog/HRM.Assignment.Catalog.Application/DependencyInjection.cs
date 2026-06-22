using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Catalog.Application;

/// <summary>
/// Composition root for the Application layer of the Catalog service.
/// Register feature handlers, validators and mapping profiles here.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // TODO: services.AddMediatR(...);
        // TODO: services.AddValidatorsFromAssembly(...);
        // TODO: services.AddAutoMapper(...);
        return services;
    }
}
