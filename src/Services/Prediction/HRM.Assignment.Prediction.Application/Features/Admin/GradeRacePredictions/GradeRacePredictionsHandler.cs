using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions;

namespace HRM.Assignment.Prediction.Application.Features.Admin.GradeRacePredictions;

internal sealed class GradeRacePredictionsHandler(
    IPredictionRepository predictions,
    IPredictionConfigRepository configs,
    IPredictionRewardRepository rewards,
    IUnitOfWork unitOfWork) : ICommandHandler<GradeRacePredictionsCommand, GradeRacePredictionsResultDto>
{
    public async Task<Result<GradeRacePredictionsResultDto>> Handle(
        GradeRacePredictionsCommand command, CancellationToken cancellationToken)
    {
        var racePredictions = await predictions.GetByRaceIdAsync(command.RaceId, cancellationToken);
        if (racePredictions.Count == 0)
            return Result.Failure<GradeRacePredictionsResultDto>(PredictionErrors.NoPredictionsForRace);

        var config = await configs.GetActiveByRaceIdAsync(command.RaceId, cancellationToken);

        var correctCount = 0;
        var wrongCount = 0;
        var rewardCreatedCount = 0;

        foreach (var prediction in racePredictions)
        {
            var isCorrect = prediction.PredictedWinnerHorseId == command.WinningHorseId;
            prediction.Grade(isCorrect);

            if (!isCorrect)
            {
                wrongCount++;
                continue;
            }

            correctCount++;

            if (config is null)
                continue;

            var rewardExists = await rewards.ExistsForPredictionAsync(prediction.Id, cancellationToken);
            if (rewardExists)
                continue;

            var reward = PredictionReward.Grant(
                prediction.Id, prediction.SpectatorUserId, config.RewardType, config.RewardValue);

            rewards.Add(reward);
            rewardCreatedCount++;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new GradeRacePredictionsResultDto(
            command.RaceId, command.WinningHorseId, racePredictions.Count,
            correctCount, wrongCount, rewardCreatedCount);
    }
}
