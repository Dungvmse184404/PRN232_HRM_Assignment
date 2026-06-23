using HRM.Assignment.Racing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Racing.Infrastructure;

/// <summary>
/// Composition root for the Infrastructure layer of the Racing service.
/// (For now: the EF Core DbContext. Repositories / message bus are added
/// when the Application/CQRS layer is built.)
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RacingDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        return services;
    }
}
