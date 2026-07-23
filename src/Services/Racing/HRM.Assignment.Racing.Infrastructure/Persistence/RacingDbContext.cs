using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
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

/// <summary>
/// EF Core context for <c>racing_db</c> (FR-09..32). Also acts as the unit of work:
/// after committing, it dispatches the domain events raised by aggregates
/// (CLAUDE.md - "commit xong mới dispatch").
/// </summary>
public sealed class RacingDbContext(
    DbContextOptions<RacingDbContext> options,
    DomainEventDispatcher dispatcher) : DbContext(options), IUnitOfWork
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

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = ChangeTracker
            .Entries<AggregateRoot<Guid>>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = aggregates.SelectMany(a => a.DomainEvents).ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        foreach (var aggregate in aggregates)
            aggregate.ClearDomainEvents();

        await dispatcher.DispatchAsync(domainEvents, cancellationToken);

        return result;
    }
}
