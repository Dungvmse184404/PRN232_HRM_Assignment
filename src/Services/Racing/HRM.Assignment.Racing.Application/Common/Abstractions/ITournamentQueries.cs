using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface ITournamentQueries
{
    Task<PagedResult<TournamentDto>> GetTournamentsAsync(
        string? search,
        TournamentStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<TournamentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
