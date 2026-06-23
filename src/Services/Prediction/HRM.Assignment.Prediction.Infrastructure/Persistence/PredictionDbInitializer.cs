using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence;

/// <summary>Applies pending migrations at startup (creates prediction_db if needed).</summary>
public static class PredictionDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PredictionDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
