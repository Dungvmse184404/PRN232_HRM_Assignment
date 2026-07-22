using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Admin.GetPredictionConfigs;

public sealed record GetPredictionConfigsQuery : IQuery<IReadOnlyList<PredictionConfigDto>>;

internal sealed class GetPredictionConfigsHandler(IPredictionConfigQueries queries)
    : IQueryHandler<GetPredictionConfigsQuery, IReadOnlyList<PredictionConfigDto>>
{
    public async Task<Result<IReadOnlyList<PredictionConfigDto>>> Handle(
        GetPredictionConfigsQuery query, CancellationToken cancellationToken) =>
        Result.Success(await queries.GetAllAsync(cancellationToken));
}
