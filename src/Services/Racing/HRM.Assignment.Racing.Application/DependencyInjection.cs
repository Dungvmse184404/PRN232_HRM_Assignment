using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Racing.Application;

/// <summary>
/// Composition root for the Application layer of the Racing service.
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
