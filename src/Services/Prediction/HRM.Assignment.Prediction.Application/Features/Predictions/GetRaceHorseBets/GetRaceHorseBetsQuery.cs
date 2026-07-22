using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.GetRaceHorseBets;

/// <summary>
/// Spectator xem ngựa nào đã được đặt cược / dự đoán trong 1 cuộc đua, kèm số lượt (FR-33/34, tính năng bổ sung).
/// Không giới hạn role — bất kỳ ai xem chi tiết cuộc đua đều xem được, giống RacesController.GetById.
/// </summary>
public sealed record GetRaceHorseBetsQuery(Guid RaceId) : IQuery<RaceHorseBetsSummaryDto>;

internal sealed class GetRaceHorseBetsHandler(IPredictionQueries queries)
    : IQueryHandler<GetRaceHorseBetsQuery, RaceHorseBetsSummaryDto>
{
    public async Task<Result<RaceHorseBetsSummaryDto>> Handle(
        GetRaceHorseBetsQuery query, CancellationToken cancellationToken)
    {
        var summary = await queries.GetRaceHorseBetsAsync(query.RaceId, cancellationToken);
        return Result.Success(summary);
    }
}
