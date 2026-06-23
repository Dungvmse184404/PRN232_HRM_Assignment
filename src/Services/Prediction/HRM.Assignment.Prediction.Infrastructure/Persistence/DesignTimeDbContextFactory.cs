using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence;

/// <summary>Lets <c>dotnet ef</c> build the context for migrations without booting the host.</summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PredictionDbContext>
{
    public PredictionDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PredictionDbContext>()
            .UseNpgsql("Host=localhost;Database=prediction_db;Username=assignment;Password=assignment")
            .Options;

        return new PredictionDbContext(options);
    }
}
