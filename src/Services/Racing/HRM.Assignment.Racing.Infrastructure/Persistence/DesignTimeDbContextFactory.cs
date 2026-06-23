using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HRM.Assignment.Racing.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> build the context for migrations without booting
/// the whole API host (whose startup connects to the database).
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<RacingDbContext>
{
    public RacingDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RacingDbContext>()
            .UseNpgsql("Host=localhost;Database=racing_db;Username=assignment;Password=assignment")
            .Options;

        return new RacingDbContext(options);
    }
}
