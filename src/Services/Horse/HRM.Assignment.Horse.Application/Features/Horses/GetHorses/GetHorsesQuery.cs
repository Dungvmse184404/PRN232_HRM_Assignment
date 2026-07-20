using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses.Enums;

namespace HRM.Assignment.Horse.Application.Features.Horses.GetHorses;

/// <summary>Lists/searches horses, paged. Filter by owner to get "my horses" (FR-06).</summary>
public sealed record GetHorsesQuery(
    Guid? OwnerUserId = null,
    string? Search = null,
    HorseStatus? Status = null,
    bool IncludeInactive = false,
    int PageNumber = 1,
    int PageSize = 20) : IQuery<PagedResult<HorseDto>>;

internal sealed class GetHorsesQueryHandler(IHorseQueries queries, IUserLookupClient userLookup)
    : IQueryHandler<GetHorsesQuery, PagedResult<HorseDto>>
{
    public async Task<Result<PagedResult<HorseDto>>> Handle(GetHorsesQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        var page = await queries.GetHorsesAsync(
            query.OwnerUserId, query.Search, query.Status, query.IncludeInactive,
            pageNumber, pageSize, cancellationToken);

        // Enrich with owner info via a single batched gRPC call (best-effort).
        var ownerIds = page.Items.Select(h => h.OwnerUserId).Distinct().ToList();
        var owners = await userLookup.GetOwnersByIdsAsync(ownerIds, cancellationToken);
        if (owners.Count == 0)
            return page;

        var enriched = page.Items
            .Select(h => owners.TryGetValue(h.OwnerUserId, out var owner)
                ? h with { OwnerEmail = owner.Email, OwnerFullName = owner.FullName }
                : h)
            .ToList();

        return PagedResult<HorseDto>.Create(enriched, page.PageNumber, page.PageSize, page.TotalCount);
    }
}
