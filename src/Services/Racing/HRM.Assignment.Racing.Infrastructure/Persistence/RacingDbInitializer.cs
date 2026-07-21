using HRM.Assignment.Racing.Domain.Tracks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Racing.Infrastructure.Persistence;

public static class RacingDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RacingDbContext>();
        await context.Database.MigrateAsync(cancellationToken);

        // Seed tracks if empty
        if (!await context.Tracks.AnyAsync(cancellationToken))
        {
            var tracks = new List<Track>
            {
                Track.Create("Trường đua Hà Nội", 1600, "Turf", "Hà Nội"),
                Track.Create("Trường đua Sài Gòn", 1800, "Dirt", "TP. Hồ Chí Minh"),
                Track.Create("Trường đua Đà Nẵng", 1400, "Turf", "Đà Nẵng"),
                Track.Create("Trường đua Quốc gia", 2000, "Synthetic", "Hà Nội"),
                Track.Create("Trường đua Hải Phòng", 1600, "Dirt", "Hải Phòng"),
            };
            context.Tracks.AddRange(tracks);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
