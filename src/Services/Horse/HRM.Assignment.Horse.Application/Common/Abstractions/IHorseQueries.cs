using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses.Enums;

namespace HRM.Assignment.Horse.Application.Common.Abstractions;

/// <summary>
/// Read-side queries over horses (FR-06..08). Kept separate from the
/// write-side <c>IHorseRepository</c> so reads project straight to DTOs.
/// </summary>
public interface IHorseQueries
{
    Task<PagedResult<HorseDto>> GetHorsesAsync(
        Guid? ownerUserId,
        string? search,
        HorseStatus? status,
        bool includeInactive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<HorseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Used by the gRPC HorseLookup service (see BuildingBlocks.Contracts/Grpc).</summary>
    Task<int> CountActiveByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Batched lookup for the gRPC HorseLookup.GetHorsesByIds service — lets other services
    /// (e.g. Racing) resolve horse ids to display-ready names without an N+1 of single calls.
    /// Returns only ids that exist and are active.
    /// </summary>
    Task<IReadOnlyList<HorseSummaryDto>> GetSummariesByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
}
