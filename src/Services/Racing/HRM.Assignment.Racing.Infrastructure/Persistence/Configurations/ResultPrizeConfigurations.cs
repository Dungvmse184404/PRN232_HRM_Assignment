using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Prizes;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Configurations;

internal sealed class RaceResultConfiguration : IEntityTypeConfiguration<RaceResult>
{
    public void Configure(EntityTypeBuilder<RaceResult> b)
    {
        b.ToTable("race_results");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.RaceEntryId).HasColumnName("race_entry_id").IsRequired();
        b.Property(x => x.HorseId).HasColumnName("horse_id").IsRequired();
        b.Property(x => x.JockeyId).HasColumnName("jockey_id");
        b.Property(x => x.FinishPosition).HasColumnName("finish_position");
        b.Property(x => x.FinishTimeMs).HasColumnName("finish_time_ms");
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        b.Property(x => x.ConfirmedBy).HasColumnName("confirmed_by");
        b.Property(x => x.ConfirmedAtUtc).HasColumnName("confirmed_at");
        b.Property(x => x.PublishedAtUtc).HasColumnName("published_at");

        b.HasOne<Race>().WithMany().HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<RaceEntry>().WithMany().HasForeignKey(x => x.RaceEntryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Jockey>().WithMany().HasForeignKey(x => x.JockeyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.RaceId, x.RaceEntryId }).IsUnique().HasDatabaseName("ux_race_results_race_entry");
    }
}

internal sealed class RaceRoundResultConfiguration : IEntityTypeConfiguration<RaceRoundResult>
{
    public void Configure(EntityTypeBuilder<RaceRoundResult> b)
    {
        b.ToTable("race_round_results");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RoundId).HasColumnName("round_id").IsRequired();
        b.Property(x => x.RaceEntryId).HasColumnName("race_entry_id").IsRequired();
        b.Property(x => x.HorseId).HasColumnName("horse_id").IsRequired();
        b.Property(x => x.JockeyId).HasColumnName("jockey_id");
        b.Property(x => x.FinishPosition).HasColumnName("finish_position").IsRequired();
        b.Property(x => x.Points).HasColumnName("points").IsRequired();
        b.Property(x => x.RecordedAtUtc).HasColumnName("recorded_at").IsRequired();

        b.HasOne<RaceRound>().WithMany().HasForeignKey(x => x.RoundId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<RaceEntry>().WithMany().HasForeignKey(x => x.RaceEntryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Jockey>().WithMany().HasForeignKey(x => x.JockeyId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.RoundId, x.RaceEntryId }).IsUnique().HasDatabaseName("ux_race_round_results_round_entry");
    }
}

internal sealed class RaceReportConfiguration : IEntityTypeConfiguration<RaceReport>
{
    public void Configure(EntityTypeBuilder<RaceReport> b)
    {
        b.ToTable("race_reports");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.RefereeUserId).HasColumnName("referee_user_id").IsRequired();
        b.Property(x => x.Summary).HasColumnName("summary").HasColumnType("text");
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();

        b.HasOne<Race>().WithMany().HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => x.RaceId).HasDatabaseName("ix_race_reports_race_id");
    }
}

internal sealed class PrizeConfiguration : IEntityTypeConfiguration<Prize>
{
    public void Configure(EntityTypeBuilder<Prize> b)
    {
        b.ToTable("prizes");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.TournamentId).HasColumnName("tournament_id");
        b.Property(x => x.RaceId).HasColumnName("race_id");
        b.Property(x => x.RaceEntryId).HasColumnName("race_entry_id");
        b.Property(x => x.HorseId).HasColumnName("horse_id").IsRequired();
        b.Property(x => x.OwnerUserId).HasColumnName("owner_user_id").IsRequired();
        b.Property(x => x.Rank).HasColumnName("rank").IsRequired();
        b.Property(x => x.Amount).HasColumnName("amount").HasPrecision(14, 2).IsRequired();
        b.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(10).HasDefaultValue("VND").IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.AwardedAtUtc).HasColumnName("awarded_at");

        b.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Race>().WithMany().HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<RaceEntry>().WithMany().HasForeignKey(x => x.RaceEntryId).OnDelete(DeleteBehavior.Restrict);

        // FR-29: chặn tạo trùng Prize cho cùng 1 hạng của cùng 1 cuộc đua (backstop cho race condition
        // khi publish 2 lần đồng thời - NULL RaceId không bị ràng buộc, theo ANSI NULL semantics).
        b.HasIndex(x => new { x.RaceId, x.Rank }).IsUnique().HasDatabaseName("ux_prizes_race_rank");
    }
}
