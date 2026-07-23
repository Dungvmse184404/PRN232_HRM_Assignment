using HRM.Assignment.BuildingBlocks.Contracts.Common;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Features.Users.SearchJockeys;

/// <summary>
/// Horse Owner tra cứu tài khoản có vai trò Jockey theo tên/email/SĐT để gửi lời mời (FR-16).
/// Vai trò bị khóa cứng thành Jockey — không cho phép caller truyền role tuỳ ý như GetUsersQuery (Admin-only).
/// </summary>
public sealed record SearchJockeysQuery(
    string? Search,
    int PageNumber = 1,
    int PageSize = 10) : IQuery<PagedResult<UserDto>>;

internal sealed class SearchJockeysQueryHandler(IUserQueries queries)
    : IQueryHandler<SearchJockeysQuery, PagedResult<UserDto>>
{
    public async Task<Result<PagedResult<UserDto>>> Handle(SearchJockeysQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 50 ? 10 : query.PageSize;

        return await queries.GetUsersAsync(
            query.Search, Role.Jockey, includeInactive: false, pageNumber, pageSize, cancellationToken);
    }
}
