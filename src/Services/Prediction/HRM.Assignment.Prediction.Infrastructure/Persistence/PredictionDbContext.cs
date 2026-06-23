using HRM.Assignment.Prediction.Domain.Predictions;
using Microsoft.EntityFrameworkCore;
using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence;

/// <summary>EF Core context for <c>prediction_db</c> (FR-33..36).</summary>
public sealed class PredictionDbContext(DbContextOptions<PredictionDbContext> options) : DbContext(options)
{
    public DbSet<PredictionConfig> PredictionConfigs => Set<PredictionConfig>();
    public DbSet<PredictionEntity> Predictions => Set<PredictionEntity>();
    public DbSet<PredictionReward> PredictionRewards => Set<PredictionReward>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PredictionDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
