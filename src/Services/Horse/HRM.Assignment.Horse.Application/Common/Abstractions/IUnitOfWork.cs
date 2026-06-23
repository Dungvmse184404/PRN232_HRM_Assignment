namespace HRM.Assignment.Horse.Application.Common.Abstractions;

/// <summary>
/// Commits the current unit of work. Domain events collected by aggregates
/// are dispatched after the transaction commits.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
