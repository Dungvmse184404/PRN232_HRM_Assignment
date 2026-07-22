using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.GetMyPredictions;

/// <summary>Spectator theo dõi kết quả dự đoán / cược của mình (FR-34).</summary>
public sealed record GetMyPredictionsQuery : IQuery<IReadOnlyList<MyPredictionDto>>;

internal sealed class GetMyPredictionsHandler(
    IPredictionQueries queries,
    ICurrentUser currentUser) : IQueryHandler<GetMyPredictionsQuery, IReadOnlyList<MyPredictionDto>>
{
    public async Task<Result<IReadOnlyList<MyPredictionDto>>> Handle(
        GetMyPredictionsQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } spectatorUserId)
            return Result.Failure<IReadOnlyList<MyPredictionDto>>(Error.Unauthorized("Cần đăng nhập."));

        var predictions = await queries.GetMyPredictionsAsync(spectatorUserId, cancellationToken);
        return Result.Success(predictions);
    }
}
