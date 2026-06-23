using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Racing.Infrastructure.Persistence;

/// <summary>Applies pending migrations at startup (creates racing_db if needed).</summary>
public static class RacingDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RacingDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
