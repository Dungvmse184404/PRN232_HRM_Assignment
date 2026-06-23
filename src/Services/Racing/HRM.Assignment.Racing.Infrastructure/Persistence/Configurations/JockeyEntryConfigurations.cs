using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Races;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Configurations;

internal sealed class JockeyConfiguration : IEntityTypeConfiguration<Jockey>
{
    public void Configure(EntityTypeBuilder<Jockey> b)
    {
        b.ToTable("jockeys");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
        b.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(200).IsRequired();
        b.Property(x => x.LicenseNo).HasColumnName("license_no").HasMaxLength(50);
        b.Property(x => x.ExperienceYears).HasColumnName("experience_years");
        b.Property(x => x.WeightKg).HasColumnName("weight_kg").HasPrecision(5, 2);
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.TotalRaces).HasColumnName("total_races").HasDefaultValue(0).IsRequired();
        b.Property(x => x.TotalWins).HasColumnName("total_wins").HasDefaultValue(0).IsRequired();
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();

        b.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("ux_jockeys_user_id");
    }
}

internal sealed class RaceEntryConfiguration : IEntityTypeConfiguration<RaceEntry>
{
    public void Configure(EntityTypeBuilder<RaceEntry> b)
    {
        b.ToTable("race_entries");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.HorseId).HasColumnName("horse_id").IsRequired();
        b.Property(x => x.OwnerUserId).HasColumnName("owner_user_id").IsRequired();
        b.Property(x => x.JockeyId).HasColumnName("jockey_id");
        b.Property(x => x.LaneNo).HasColumnName("lane_no");
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        b.Property(x => x.RegisteredAtUtc).HasColumnName("registered_at").IsRequired();
        b.Property(x => x.ConfirmedAtUtc).HasColumnName("confirmed_at");

        b.HasOne<Race>().WithMany().HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<Jockey>().WithMany().HasForeignKey(x => x.JockeyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.RaceId, x.HorseId }).IsUnique().HasDatabaseName("ux_race_entries_race_horse");
        b.HasIndex(x => x.HorseId).HasDatabaseName("ix_race_entries_horse_id");
    }
}

internal sealed class JockeyInvitationConfiguration : IEntityTypeConfiguration<JockeyInvitation>
{
    public void Configure(EntityTypeBuilder<JockeyInvitation> b)
    {
        b.ToTable("jockey_invitations");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.HorseId).HasColumnName("horse_id").IsRequired();
        b.Property(x => x.OwnerUserId).HasColumnName("owner_user_id").IsRequired();
        b.Property(x => x.JockeyId).HasColumnName("jockey_id").IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.Message).HasColumnName("message").HasMaxLength(500);
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        b.Property(x => x.InvitedAtUtc).HasColumnName("invited_at").IsRequired();
        b.Property(x => x.RespondedAtUtc).HasColumnName("responded_at");

        b.HasOne<Race>().WithMany().HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<Jockey>().WithMany().HasForeignKey(x => x.JockeyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.RaceId).HasDatabaseName("ix_jockey_invitations_race_id");
    }
}
