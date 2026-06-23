using HRM.Assignment.Prediction.Domain.Predictions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Configurations;

internal sealed class PredictionConfigConfiguration : IEntityTypeConfiguration<PredictionConfig>
{
    public void Configure(EntityTypeBuilder<PredictionConfig> b)
    {
        b.ToTable("prediction_configs");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.Rules).HasColumnName("rules").HasMaxLength(1000);
        b.Property(x => x.RewardType).HasColumnName("reward_type").HasConversion<short>().IsRequired();
        b.Property(x => x.RewardValue).HasColumnName("reward_value").HasPrecision(12, 2);
        b.Property(x => x.PredictionDeadline).HasColumnName("prediction_deadline");
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        b.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired();
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();

        b.HasIndex(x => x.RaceId).HasDatabaseName("ix_prediction_configs_race_id");
    }
}

internal sealed class PredictionConfiguration : IEntityTypeConfiguration<PredictionEntity>
{
    public void Configure(EntityTypeBuilder<PredictionEntity> b)
    {
        b.ToTable("predictions");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.SpectatorUserId).HasColumnName("spectator_user_id").IsRequired();
        b.Property(x => x.PredictedWinnerHorseId).HasColumnName("predicted_winner_horse_id").IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();
        b.Property(x => x.LockedAtUtc).HasColumnName("locked_at");

        b.HasIndex(x => new { x.RaceId, x.SpectatorUserId }).IsUnique().HasDatabaseName("ux_predictions_race_spectator");
    }
}

internal sealed class PredictionRewardConfiguration : IEntityTypeConfiguration<PredictionReward>
{
    public void Configure(EntityTypeBuilder<PredictionReward> b)
    {
        b.ToTable("prediction_rewards");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.PredictionId).HasColumnName("prediction_id").IsRequired();
        b.Property(x => x.SpectatorUserId).HasColumnName("spectator_user_id").IsRequired();
        b.Property(x => x.RewardType).HasColumnName("reward_type").HasConversion<short>().IsRequired();
        b.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2);
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();

        b.HasOne<PredictionEntity>().WithMany().HasForeignKey(x => x.PredictionId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => x.PredictionId).HasDatabaseName("ix_prediction_rewards_prediction_id");
    }
}
