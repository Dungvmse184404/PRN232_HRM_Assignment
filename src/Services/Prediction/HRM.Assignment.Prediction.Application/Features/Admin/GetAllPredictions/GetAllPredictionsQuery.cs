using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Admin.GetAllPredictions;

public sealed record GetAllPredictionsQuery : IQuery<IReadOnlyList<PredictionDto>>;

internal sealed class GetAllPredictionsHandler(IPredictionQueries queries)
    : IQueryHandler<GetAllPredictionsQuery, IReadOnlyList<PredictionDto>>
{
    public async Task<Result<IReadOnlyList<PredictionDto>>> Handle(
        GetAllPredictionsQuery query, CancellationToken cancellationToken) =>
        Result.Success(await queries.GetAllAsync(cancellationToken));
}
