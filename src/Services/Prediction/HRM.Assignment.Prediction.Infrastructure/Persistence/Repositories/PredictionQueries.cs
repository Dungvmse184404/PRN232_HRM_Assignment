using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class PredictionQueries(PredictionDbContext context) : IPredictionQueries
{
    public async Task<IReadOnlyList<MyPredictionDto>> GetMyPredictionsAsync(
        Guid spectatorUserId, CancellationToken cancellationToken = default)
    {
        var predictions = await context.Predictions
            .AsNoTracking()
            .Where(x => x.SpectatorUserId == spectatorUserId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var rewards = await context.PredictionRewards
            .AsNoTracking()
            .Where(x => x.SpectatorUserId == spectatorUserId)
            .ToListAsync(cancellationToken);

        return predictions.Select(p =>
        {
            var reward = rewards.FirstOrDefault(r => r.PredictionId == p.Id);
            var rewardDto = reward is null
                ? null
                : new PredictionRewardDto(
                    reward.Id, reward.PredictionId, reward.SpectatorUserId,
                    (short)reward.RewardType, reward.RewardType.ToString(),
                    reward.Amount, (short)reward.Status, reward.Status.ToString(), reward.CreatedAtUtc);

            return new MyPredictionDto(
                p.Id, p.RaceId, p.PredictedWinnerHorseId, p.StakeAmount, p.PayoutAmount,
                (short)p.Status, p.Status.ToString(), p.CreatedAtUtc, p.LockedAtUtc, rewardDto);
        }).ToList();
    }

    public async Task<IReadOnlyList<PredictionDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var predictions = await context.Predictions
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return predictions.Select(p => new PredictionDto(
            p.Id, p.RaceId, p.SpectatorUserId, p.PredictedWinnerHorseId, p.StakeAmount, p.PayoutAmount,
            (short)p.Status, p.Status.ToString(), p.CreatedAtUtc, p.LockedAtUtc)).ToList();
    }

    public async Task<RaceHorseBetsSummaryDto> GetRaceHorseBetsAsync(
        Guid raceId, CancellationToken cancellationToken = default)
    {
        var groups = await context.Predictions
            .AsNoTracking()
            .Where(x => x.RaceId == raceId)
            .GroupBy(x => x.PredictedWinnerHorseId)
            .Select(g => new RaceHorseBetDto(g.Key, g.Count(), g.Sum(x => x.StakeAmount)))
            .ToListAsync(cancellationToken);

        var horses = groups.OrderByDescending(x => x.TotalStake).ToList();
        var total = horses.Sum(x => x.BetCount);
        var totalPool = horses.Sum(x => x.TotalStake);

        return new RaceHorseBetsSummaryDto(raceId, total, totalPool, horses);
    }

    public async Task<PendingBetsSummaryDto> GetPendingBetsSummaryAsync(
        Guid raceId, CancellationToken cancellationToken = default)
    {
        var pending = await context.Predictions
            .AsNoTracking()
            .Where(x => x.RaceId == raceId && x.Status == PredictionStatus.Submitted)
            .Select(x => x.StakeAmount)
            .ToListAsync(cancellationToken);

        return new PendingBetsSummaryDto(raceId, pending.Count, pending.Sum());
    }
}
