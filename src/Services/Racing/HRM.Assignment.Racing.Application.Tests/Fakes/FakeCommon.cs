using HRM.Assignment.Racing.Application.Common.Abstractions;

namespace HRM.Assignment.Racing.Application.Tests.Fakes;

internal sealed class FakeCurrentUser(Guid? userId, string? role = null) : ICurrentUser
{
    public Guid? UserId { get; } = userId;
    public bool IsInRole(string role2) => role is not null && role == role2;
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveChangesCallCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveChangesCallCount++;
        return Task.FromResult(0);
    }
}
