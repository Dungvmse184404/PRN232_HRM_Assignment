using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Common.Abstractions;

/// <summary>
/// Read-side queries over accounts (FR-04). Kept separate from the
/// write-side <c>IUserRepository</c> so reads can project straight to DTOs.
/// </summary>
public interface IUserQueries
{
    Task<PagedResult<UserDto>> GetUsersAsync(
        string? search,
        Role? role,
        bool includeInactive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Batch lookup, used by the gRPC UserLookup service (see BuildingBlocks.Contracts/Grpc).</summary>
    Task<IReadOnlyList<UserDto>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
}
