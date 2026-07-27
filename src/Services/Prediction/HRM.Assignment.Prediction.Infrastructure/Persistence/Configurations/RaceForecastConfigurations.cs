using HRM.Assignment.Prediction.Domain.Forecasts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Configurations;

internal sealed class RaceForecastConfiguration : IEntityTypeConfiguration<RaceForecast>
{
    public void Configure(EntityTypeBuilder<RaceForecast> b)
    {
        b.ToTable("race_forecasts");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.Model).HasColumnName("model").HasMaxLength(100).IsRequired();
        b.Property(x => x.PromptVersion).HasColumnName("prompt_version").HasMaxLength(20).IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.GeneratedAtUtc).HasColumnName("generated_at").IsRequired();
        b.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at").IsRequired();
        b.Property(x => x.RawResponse).HasColumnName("raw_response");

        b.HasMany(x => x.Horses)
            .WithOne()
            .HasForeignKey(h => h.RaceForecastId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Navigation(x => x.Horses).UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasIndex(x => x.RaceId).HasDatabaseName("ix_race_forecasts_race_id");
    }
}

internal sealed class RaceForecastHorseConfiguration : IEntityTypeConfiguration<RaceForecastHorse>
{
    public void Configure(EntityTypeBuilder<RaceForecastHorse> b)
    {
        b.ToTable("race_forecast_horses");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceForecastId).HasColumnName("race_forecast_id").IsRequired();
        b.Property(x => x.HorseId).HasColumnName("horse_id").IsRequired();
        b.Property(x => x.WinProbability).HasColumnName("win_probability").HasPrecision(6, 4).IsRequired();
        b.Property(x => x.Reasoning).HasColumnName("reasoning").HasMaxLength(1000);
        b.Property(x => x.SuggestedOdds).HasColumnName("suggested_odds").HasPrecision(10, 2).IsRequired();

        b.HasIndex(x => x.RaceForecastId).HasDatabaseName("ix_race_forecast_horses_forecast_id");
    }
}
