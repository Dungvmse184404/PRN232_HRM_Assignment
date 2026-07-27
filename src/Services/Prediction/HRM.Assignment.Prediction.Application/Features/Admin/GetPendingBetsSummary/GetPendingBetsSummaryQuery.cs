using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Admin.GetPendingBetsSummary;

/// <summary>
/// Admin xem trước tác động hoàn tiền của 1 race trước khi hủy (hoặc kiểm tra race đã hủy còn
/// sót cược chưa hoàn hay không). Xem mục "hủy cuộc đua" trong PREDICTION_BETTING_PLAN.md.
/// </summary>
public sealed record GetPendingBetsSummaryQuery(Guid RaceId) : IQuery<PendingBetsSummaryDto>;

internal sealed class GetPendingBetsSummaryHandler(
    IPredictionQueries queries) : IQueryHandler<GetPendingBetsSummaryQuery, PendingBetsSummaryDto>
{
    public async Task<Result<PendingBetsSummaryDto>> Handle(
        GetPendingBetsSummaryQuery query, CancellationToken cancellationToken)
    {
        var summary = await queries.GetPendingBetsSummaryAsync(query.RaceId, cancellationToken);
        return Result.Success(summary);
    }
}
