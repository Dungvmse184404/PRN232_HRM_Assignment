using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions;
using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.SubmitPrediction;

internal sealed class SubmitPredictionHandler(
    IPredictionRepository predictions,
    IPredictionConfigRepository configs,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<SubmitPredictionCommand, PredictionDto>
{
    public async Task<Result<PredictionDto>> Handle(SubmitPredictionCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } spectatorUserId)
            return Result.Failure<PredictionDto>(Error.Unauthorized("Cần đăng nhập để đặt cược."));

        var config = await configs.GetActiveByRaceIdAsync(command.RaceId, cancellationToken);
        if (config?.PredictionDeadline is { } deadline && DateTime.UtcNow > deadline)
            return Result.Failure<PredictionDto>(PredictionErrors.DeadlinePassed);

        var existing = await predictions.GetByRaceAndSpectatorAsync(command.RaceId, spectatorUserId, cancellationToken);
        if (existing is not null)
            return Result.Failure<PredictionDto>(PredictionErrors.AlreadyPredicted);

        var prediction = PredictionEntity.Submit(command.RaceId, spectatorUserId, command.PredictedWinnerHorseId);

        predictions.Add(prediction);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(prediction);
    }

    internal static PredictionDto MapToDto(PredictionEntity p) => new(
        p.Id, p.RaceId, p.SpectatorUserId, p.PredictedWinnerHorseId,
        (short)p.Status, p.Status.ToString(), p.CreatedAtUtc, p.LockedAtUtc);
}
