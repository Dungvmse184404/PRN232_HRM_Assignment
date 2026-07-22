using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Tracks;
using HRM.Assignment.Racing.Domain.Tournaments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Configurations;

internal sealed class RaceConfiguration : IEntityTypeConfiguration<Race>
{
    public void Configure(EntityTypeBuilder<Race> b)
    {
        b.ToTable("races");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.TournamentId).HasColumnName("tournament_id").IsRequired();
        b.Property(x => x.TrackId).HasColumnName("track_id").IsRequired();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        b.Property(x => x.ScheduledStart).HasColumnName("scheduled_start").IsRequired();
        b.Property(x => x.ScheduledEnd).HasColumnName("scheduled_end");
        b.Property(x => x.DistanceM).HasColumnName("distance_m").IsRequired();
        b.Property(x => x.MaxHorses).HasColumnName("max_horses").IsRequired();
        b.Property(x => x.RegistrationDeadline).HasColumnName("registration_deadline");
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();
        b.Property(x => x.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);

        b.HasQueryFilter(x => x.IsActive);

        b.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<Track>().WithMany().HasForeignKey(x => x.TrackId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => x.TournamentId).HasDatabaseName("ix_races_tournament_id");
        b.HasIndex(x => x.TrackId).HasDatabaseName("ix_races_track_id");
    }
}

internal sealed class RaceRoundConfiguration : IEntityTypeConfiguration<RaceRound>
{
    public void Configure(EntityTypeBuilder<RaceRound> b)
    {
        b.ToTable("race_rounds");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.RaceId).HasColumnName("race_id").IsRequired();
        b.Property(x => x.RoundNumber).HasColumnName("round_number").IsRequired();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(100);
        b.Property(x => x.ScheduledTime).HasColumnName("scheduled_time");
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();

        b.HasOne<Race>().WithMany(x => x.Rounds).HasForeignKey(x => x.RaceId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => new { x.RaceId, x.RoundNumber }).IsUnique().HasDatabaseName("ux_race_rounds_race_round");
    }
}
