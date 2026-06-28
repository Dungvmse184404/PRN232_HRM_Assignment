using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Abstractions;

public interface IRaceEntryQueries
{
    Task<PagedResult<RaceEntryDto>> GetEntriesAsync(
        Guid? raceId,
        Guid? horseId,
        Guid? ownerUserId,
        Guid? jockeyId,
        EntryStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<RaceEntryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
