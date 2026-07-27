using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Domain.Forecasts;
using HRM.Assignment.Prediction.Domain.Predictions;
using Microsoft.EntityFrameworkCore;
using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence;

/// <summary>EF Core context for <c>prediction_db</c> (FR-33..36). Also acts as the unit of work.</summary>
public sealed class PredictionDbContext(DbContextOptions<PredictionDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<PredictionConfig> PredictionConfigs => Set<PredictionConfig>();
    public DbSet<PredictionEntity> Predictions => Set<PredictionEntity>();
    public DbSet<PredictionReward> PredictionRewards => Set<PredictionReward>();
    public DbSet<SpectatorWallet> SpectatorWallets => Set<SpectatorWallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
    public DbSet<RaceForecast> RaceForecasts => Set<RaceForecast>();
    public DbSet<RaceForecastHorse> RaceForecastHorses => Set<RaceForecastHorse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PredictionDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
