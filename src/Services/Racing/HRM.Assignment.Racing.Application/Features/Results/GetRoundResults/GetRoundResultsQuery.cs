using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Results.GetRoundResults;

/// <summary>
/// Referee/Admin xem kết quả theo từng vòng đua (thứ tự về đích + điểm) và bảng tổng điểm/hạng
/// cộng dồn của cả cuộc đua, để hiển thị/chỉnh sửa trong tab "Chốt kết quả".
/// </summary>
public sealed record GetRoundResultsQuery(Guid RaceId) : IQuery<RaceRoundResultsDto>;

internal sealed class GetRoundResultsQueryHandler(
    IResultQueries results,
    IOfficiatingRepository officiating,
    ICurrentUser currentUser) : IQueryHandler<GetRoundResultsQuery, RaceRoundResultsDto>
{
    public async Task<Result<RaceRoundResultsDto>> Handle(GetRoundResultsQuery query, CancellationToken cancellationToken)
    {
        var isPrivileged = currentUser.IsInRole("Admin");
        if (!isPrivileged && currentUser.UserId is { } userId)
            isPrivileged = await officiating.ExistsAssignmentAsync(query.RaceId, userId, cancellationToken);

        if (!isPrivileged)
            return Result.Failure<RaceRoundResultsDto>(
                new Error("Referee.Forbidden", "Bạn không được phân công cho cuộc đua này."));

        var dto = await results.GetRoundResultsAsync(query.RaceId, cancellationToken);
        return Result.Success(dto);
    }
}
