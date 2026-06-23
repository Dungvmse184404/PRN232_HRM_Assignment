using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Horse.Infrastructure.Persistence;

/// <summary>Applies pending migrations at startup (creates horse_db if needed).</summary>
public static class HorseDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HorseDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
