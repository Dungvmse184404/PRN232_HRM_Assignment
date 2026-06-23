using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using Microsoft.EntityFrameworkCore;
using HorseEntity = HRM.Assignment.Horse.Domain.Horses.Horse;

namespace HRM.Assignment.Horse.Infrastructure.Persistence;

/// <summary>
/// EF Core context for <c>horse_db</c>. Also acts as the unit of work:
/// after committing, it dispatches the domain events raised by aggregates
/// (CLAUDE.md — "commit xong mới dispatch").
/// </summary>
public sealed class HorseDbContext(
    DbContextOptions<HorseDbContext> options,
    DomainEventDispatcher dispatcher) : DbContext(options), IUnitOfWork
{
    public DbSet<HorseEntity> Horses => Set<HorseEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HorseDbContext).Assembly);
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
