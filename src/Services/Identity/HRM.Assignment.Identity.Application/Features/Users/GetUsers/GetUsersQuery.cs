using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Features.Users.GetUsers;

/// <summary>Lists/searches accounts by email or role, paged (FR-04 TC02).</summary>
public sealed record GetUsersQuery(
    string? Search = null,
    Role? Role = null,
    bool IncludeInactive = false,
    int PageNumber = 1,
    int PageSize = 20) : IQuery<PagedResult<UserDto>>;

internal sealed class GetUsersQueryHandler(IUserQueries queries)
    : IQueryHandler<GetUsersQuery, PagedResult<UserDto>>
{
    public async Task<Result<PagedResult<UserDto>>> Handle(GetUsersQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        return await queries.GetUsersAsync(
            query.Search, query.Role, query.IncludeInactive, pageNumber, pageSize, cancellationToken);
    }
}
