using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IRaceQueries
{
    Task<PagedResult<RaceDto>> GetRacesAsync(
        Guid? tournamentId,
        string? search,
        RaceStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<RaceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
