using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Identity.Infrastructure.Persistence;

/// <summary>
/// EF Core context for <c>identity_db</c>. Also acts as the unit of work:
/// after committing, it dispatches the domain events raised by aggregates
/// (CLAUDE.md - "commit xong mới dispatch").
/// </summary>
public sealed class IdentityDbContext(
    DbContextOptions<IdentityDbContext> options,
    DomainEventDispatcher dispatcher) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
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
