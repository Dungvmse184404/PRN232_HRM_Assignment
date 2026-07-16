using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.GetMyPerformance;

/// <summary>FR-32 — Jockey xem thành tích cá nhân. UserId lấy từ JWT, map sang Jockey qua GetByUserIdAsync. Chỉ tính result Published.</summary>
public sealed record GetMyPerformanceQuery(Guid? TournamentId) : IQuery<JockeyPerformanceDto>;

internal sealed class GetMyPerformanceHandler(
    IResultQueries results,
    IJockeyQueries jockeys,
    ICurrentUser currentUser) : IQueryHandler<GetMyPerformanceQuery, JockeyPerformanceDto>
{
    public async Task<Result<JockeyPerformanceDto>> Handle(GetMyPerformanceQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure<JockeyPerformanceDto>(Error.Unauthorized("Chưa đăng nhập."));

        var jockey = await jockeys.GetByUserIdAsync(userId, cancellationToken);
        if (jockey is null)
            return Result.Failure<JockeyPerformanceDto>(new Error("Jockey.NotFound", "Không tìm thấy hồ sơ jockey của bạn."));

        return await results.GetJockeyPerformanceAsync(jockey.Id, query.TournamentId, cancellationToken);
    }
}
