using HRM.Assignment.Prediction.Domain.Predictions;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IPredictionConfigRepository
{
    Task<PredictionConfig?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PredictionConfig?> GetActiveByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default);

    Task<bool> HasActiveForRaceAsync(Guid raceId, CancellationToken cancellationToken = default);

    void Add(PredictionConfig config);
}
