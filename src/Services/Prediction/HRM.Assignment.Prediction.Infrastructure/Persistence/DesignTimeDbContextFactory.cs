using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> build the context for migrations without booting the whole API host.
/// Reads the connection string from <c>HRM.Assignment.Prediction.API/appsettings*.json</c> so it
/// never drifts from what the running app actually uses - do NOT hardcode a connection string here.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PredictionDbContext>
{
    public PredictionDbContext CreateDbContext(string[] args)
    {
        // AppContext.BaseDirectory = .../Services/Prediction/HRM.Assignment.Prediction.Infrastructure/bin/<Config>/net8.0/
        // Go up 4 levels to reach Services/Prediction/, then into the API project's appsettings.
        var serviceRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        var apiDir = Path.Combine(serviceRoot, "HRM.Assignment.Prediction.API");

        var configuration = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(apiDir, "appsettings.json"), optional: true)
            .AddJsonFile(Path.Combine(apiDir, "appsettings.Development.json"), optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                $"Không đọc được ConnectionStrings:Default từ '{apiDir}/appsettings.json'. " +
                "Hãy build HRM.Assignment.Prediction.API trước, hoặc kiểm tra lại appsettings.json có key này không.");

        var options = new DbContextOptionsBuilder<PredictionDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new PredictionDbContext(options);
    }
}
