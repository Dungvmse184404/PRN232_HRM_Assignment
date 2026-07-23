using HRM.Assignment.Racing.Domain.Tournaments;
using HRM.Assignment.Racing.Domain.Tracks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Racing.Infrastructure.Persistence.Configurations;

internal sealed class TournamentConfiguration : IEntityTypeConfiguration<Tournament>
{
    public void Configure(EntityTypeBuilder<Tournament> b)
    {
        b.ToTable("tournaments", t =>
            t.HasCheckConstraint("ck_tournaments_dates", "end_date >= start_date"));

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        b.Property(x => x.Description).HasColumnName("description").HasMaxLength(1000);
        b.Property(x => x.Location).HasColumnName("location").HasMaxLength(200);
        b.Property(x => x.StartDate).HasColumnName("start_date").IsRequired();
        b.Property(x => x.EndDate).HasColumnName("end_date").IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasConversion<short>().IsRequired();
        b.Property(x => x.TotalPrizePool).HasColumnName("total_prize_pool").HasPrecision(14, 2);
        b.Property(x => x.MaxSlots).HasColumnName("max_slots");
        b.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired();
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at").IsRequired();
        b.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at");
    }
}

internal sealed class TournamentStandingConfiguration : IEntityTypeConfiguration<TournamentStanding>
{
    public void Configure(EntityTypeBuilder<TournamentStanding> b)
    {
        b.ToTable("tournament_standings");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.TournamentId).HasColumnName("tournament_id").IsRequired();
        b.Property(x => x.HorseId).HasColumnName("horse_id");
        b.Property(x => x.JockeyId).HasColumnName("jockey_id");
        b.Property(x => x.Points).HasColumnName("points").HasDefaultValue(0).IsRequired();
        b.Property(x => x.Wins).HasColumnName("wins").HasDefaultValue(0).IsRequired();
        b.Property(x => x.Rank).HasColumnName("rank");
        b.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at");

        b.HasOne<Tournament>().WithMany().HasForeignKey(x => x.TournamentId).OnDelete(DeleteBehavior.Cascade);
        b.HasIndex(x => x.TournamentId).HasDatabaseName("ix_tournament_standings_tournament_id");

        // FR-29/30: mỗi ngựa chỉ có 1 dòng standing / giải đấu (backstop cho race condition khi publish
        // 2 lần đồng thời). NULL HorseId không bị ràng buộc, theo ANSI NULL semantics.
        b.HasIndex(x => new { x.TournamentId, x.HorseId }).IsUnique().HasDatabaseName("ux_tournament_standings_tournament_horse");
    }
}

internal sealed class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> b)
    {
        b.ToTable("tracks");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        b.Property(x => x.LengthM).HasColumnName("length_m").IsRequired();
        b.Property(x => x.SurfaceType).HasColumnName("surface_type").HasMaxLength(50);
        b.Property(x => x.Location).HasColumnName("location").HasMaxLength(200);
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
    }
}
