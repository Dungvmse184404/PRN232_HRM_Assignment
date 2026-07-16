using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Results.GetRaceResults;

/// <summary>FR-30 — kết quả cuộc đua. Spectator chỉ xem khi đã Published; Admin/referee được phân công xem được cả bản chưa công bố.</summary>
public sealed record GetRaceResultsQuery(Guid RaceId) : IQuery<RaceResultsSummaryDto>;

internal sealed class GetRaceResultsHandler(
    IResultQueries results,
    IOfficiatingRepository officiating,
    ICurrentUser currentUser) : IQueryHandler<GetRaceResultsQuery, RaceResultsSummaryDto>
{
    public async Task<Result<RaceResultsSummaryDto>> Handle(GetRaceResultsQuery query, CancellationToken cancellationToken)
    {
        var isPrivileged = currentUser.IsInRole("Admin");
        if (!isPrivileged && currentUser.UserId is { } userId)
            isPrivileged = await officiating.ExistsAssignmentAsync(query.RaceId, userId, cancellationToken);

        var summary = await results.GetRaceResultsSummaryAsync(query.RaceId, isPrivileged, cancellationToken);
        if (summary is null)
            return Result.Failure<RaceResultsSummaryDto>(new Error("Race.NotFound", $"Không tìm thấy cuộc đua '{query.RaceId}'."));

        if (!isPrivileged && !summary.IsOfficial)
            return Result.Failure<RaceResultsSummaryDto>(new Error("Result.NotPublished", "Kết quả cuộc đua chưa được công bố."));

        return summary;
    }
}
