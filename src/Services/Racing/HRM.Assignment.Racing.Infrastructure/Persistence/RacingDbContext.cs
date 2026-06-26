using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Officiating;
using HRM.Assignment.Racing.Domain.Prizes;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Results;
using HRM.Assignment.Racing.Domain.Tournaments;
using HRM.Assignment.Racing.Domain.Tracks;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Racing.Infrastructure.Persistence;

/// <summary>EF Core context for <c>racing_db</c> (FR-09..32).</summary>
public sealed class RacingDbContext(DbContextOptions<RacingDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<TournamentStanding> TournamentStandings => Set<TournamentStanding>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Race> Races => Set<Race>();
    public DbSet<RaceRound> RaceRounds => Set<RaceRound>();
    public DbSet<Jockey> Jockeys => Set<Jockey>();
    public DbSet<RaceEntry> RaceEntries => Set<RaceEntry>();
    public DbSet<JockeyInvitation> JockeyInvitations => Set<JockeyInvitation>();
    public DbSet<RefereeAssignment> RefereeAssignments => Set<RefereeAssignment>();
    public DbSet<HorseInspection> HorseInspections => Set<HorseInspection>();
    public DbSet<Violation> Violations => Set<Violation>();
    public DbSet<RaceResult> RaceResults => Set<RaceResult>();
    public DbSet<RaceReport> RaceReports => Set<RaceReport>();
    public DbSet<Prize> Prizes => Set<Prize>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RacingDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
