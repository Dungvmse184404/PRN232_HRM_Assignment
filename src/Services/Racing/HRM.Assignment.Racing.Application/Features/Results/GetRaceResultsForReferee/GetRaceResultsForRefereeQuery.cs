using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Results.GetRaceResultsForReferee;

/// <summary>
/// FR-27: Referee/Admin xem danh sách RaceResult (kèm Id thật + Status) của một cuộc đua để
/// ghi nhận/xác nhận từng dòng. Khác <c>GetRaceResultsQuery</c> (FR-30 - chỉ trả bản đã Published
/// cho người ngoài, không có Id/Status) — đây là view quản trị nội bộ cho referee được phân công.
/// </summary>
public sealed record GetRaceResultsForRefereeQuery(Guid RaceId) : IQuery<IReadOnlyList<RaceResultDto>>;

internal sealed class GetRaceResultsForRefereeQueryHandler(
    IResultQueries results,
    IOfficiatingRepository officiating,
    ICurrentUser currentUser) : IQueryHandler<GetRaceResultsForRefereeQuery, IReadOnlyList<RaceResultDto>>
{
    public async Task<Result<IReadOnlyList<RaceResultDto>>> Handle(
        GetRaceResultsForRefereeQuery query, CancellationToken cancellationToken)
    {
        var isPrivileged = currentUser.IsInRole("Admin");
        if (!isPrivileged && currentUser.UserId is { } userId)
            isPrivileged = await officiating.ExistsAssignmentAsync(query.RaceId, userId, cancellationToken);

        if (!isPrivileged)
            return Result.Failure<IReadOnlyList<RaceResultDto>>(
                new Error("Referee.Forbidden", "Bạn không được phân công cho cuộc đua này."));

        var list = (await results.GetRaceResultsAsync(query.RaceId, cancellationToken)).ToList();
        return Result.Success<IReadOnlyList<RaceResultDto>>(list);
    }
}
