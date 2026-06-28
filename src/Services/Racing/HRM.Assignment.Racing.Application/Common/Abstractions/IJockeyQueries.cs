using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IJockeyQueries
{
    Task<PagedResult<JockeyDto>> GetJockeysAsync(
        string? search,
        JockeyStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<JockeyDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<JockeyDto?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
