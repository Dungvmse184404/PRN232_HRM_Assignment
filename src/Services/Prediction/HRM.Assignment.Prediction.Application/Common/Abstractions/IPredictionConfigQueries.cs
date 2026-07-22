using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IPredictionConfigQueries
{
    Task<IReadOnlyList<PredictionConfigDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
