using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Officiating;
using HRM.Assignment.Racing.Domain.Races;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Configurations;

internal sealed class RefereeAssignmentConfiguration : IEntityTypeConfiguration<RefereeAssignment>
{
    public void Configure(EntityTypeBuilder<RefereeAssignment> b)
    {
        b.ToTable("referee_assignments");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.RefereeUserId).HasColumnName("referee_user_id").IsRequired();
        b.Property(x => x.AssignedBy).HasColumnName("assigned_by").IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.AssignedAtUtc).HasColumnName("assigned_at").IsRequired();

        b.HasOne<Race>().WithMany().HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.RaceId, x.RefereeUserId }).IsUnique().HasDatabaseName("ux_referee_assignments_race_referee");
    }
}

internal sealed class HorseInspectionConfiguration : IEntityTypeConfiguration<HorseInspection>
{
    public void Configure(EntityTypeBuilder<HorseInspection> b)
    {
        b.ToTable("horse_inspections");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceEntryId).HasColumnName("race_entry_id").IsRequired();
        b.Property(x => x.RefereeUserId).HasColumnName("referee_user_id").IsRequired();
        b.Property(x => x.Result).HasColumnName("result").HasConversion<short>().IsRequired();
        b.Property(x => x.Note).HasColumnName("note").HasMaxLength(500);
        b.Property(x => x.InspectedAtUtc).HasColumnName("inspected_at").IsRequired();

        b.HasOne<RaceEntry>().WithMany().HasForeignKey(x => x.RaceEntryId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => x.RaceEntryId).HasDatabaseName("ix_horse_inspections_race_entry_id");
    }
}

internal sealed class ViolationConfiguration : IEntityTypeConfiguration<Violation>
{
    public void Configure(EntityTypeBuilder<Violation> b)
    {
        b.ToTable("violations");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.RaceEntryId).HasColumnName("race_entry_id");
        b.Property(x => x.JockeyId).HasColumnName("jockey_id");
        b.Property(x => x.Type).HasColumnName("type").HasMaxLength(100).IsRequired();
        b.Property(x => x.Severity).HasColumnName("severity").HasConversion<short>().IsRequired();
        b.Property(x => x.Penalty).HasColumnName("penalty").HasMaxLength(200);
        b.Property(x => x.Note).HasColumnName("note").HasMaxLength(500);
        b.Property(x => x.RecordedBy).HasColumnName("recorded_by").IsRequired();
        b.Property(x => x.RecordedAtUtc).HasColumnName("recorded_at").IsRequired();

        b.HasOne<Race>().WithMany().HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<RaceEntry>().WithMany().HasForeignKey(x => x.RaceEntryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Jockey>().WithMany().HasForeignKey(x => x.JockeyId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.RaceId).HasDatabaseName("ix_violations_race_id");
    }
}
