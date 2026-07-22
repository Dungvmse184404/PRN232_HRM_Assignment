using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IPredictionRepository
{
    Task<PredictionEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PredictionEntity?> GetByRaceAndSpectatorAsync(
        Guid raceId, Guid spectatorUserId, CancellationToken cancellationToken = default);

    Task<List<PredictionEntity>> GetByRaceIdAsync(Guid raceId, CancellationToken cancellationToken = default);

    void Add(PredictionEntity prediction);
}
