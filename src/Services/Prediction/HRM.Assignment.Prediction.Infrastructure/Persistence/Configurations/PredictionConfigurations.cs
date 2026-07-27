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
        b.Property(x => x.MinStake).HasColumnName("min_stake").HasPrecision(12, 2);
        b.Property(x => x.MaxStake).HasColumnName("max_stake").HasPrecision(12, 2);
        b.Property(x => x.HouseCutPercent).HasColumnName("house_cut_percent").HasPrecision(5, 4).HasDefaultValue(0m).IsRequired();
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
        b.Property(x => x.StakeAmount).HasColumnName("stake_amount").HasPrecision(12, 2).HasDefaultValue(0m).IsRequired();
        b.Property(x => x.PayoutAmount).HasColumnName("payout_amount").HasPrecision(12, 2);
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

internal sealed class SpectatorWalletConfiguration : IEntityTypeConfiguration<SpectatorWallet>
{
    public void Configure(EntityTypeBuilder<SpectatorWallet> b)
    {
        b.ToTable("spectator_wallets");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.SpectatorUserId).HasColumnName("spectator_user_id").IsRequired();
        b.Property(x => x.Balance).HasColumnName("balance").HasPrecision(12, 2).HasDefaultValue(0m).IsRequired();
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();
        b.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at").IsRequired();

        // Shadow property (không có trên domain entity) ánh xạ vào cột hệ thống Postgres
        // "xmin" - dùng làm optimistic concurrency token để chống lost-update khi 2 request
        // cùng lúc Debit/Credit ví (xem mục 9, PREDICTION_BETTING_PLAN.md).
        b.Property<uint>("Version").IsRowVersion();

        b.HasIndex(x => x.SpectatorUserId).IsUnique().HasDatabaseName("ux_wallets_spectator");
    }
}

internal sealed class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> b)
    {
        b.ToTable("wallet_transactions");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.WalletId).HasColumnName("wallet_id").IsRequired();
        b.Property(x => x.Type).HasColumnName("type").HasConversion<short>().IsRequired();
        b.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2).IsRequired();
        b.Property(x => x.BalanceAfter).HasColumnName("balance_after").HasPrecision(12, 2).IsRequired();
        b.Property(x => x.RelatedPredictionId).HasColumnName("related_prediction_id");
        b.Property(x => x.Note).HasColumnName("note").HasMaxLength(500);
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();

        b.HasOne<SpectatorWallet>().WithMany().HasForeignKey(x => x.WalletId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => x.WalletId).HasDatabaseName("ix_wallet_transactions_wallet_id");
    }
}
