using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Application.Features.Admin.GradeRacePredictions;

/// <summary>
/// Chấm kết quả + chia thưởng theo parimutuel (FR-36/40): tổng pool cược của cả race được
/// chia lại cho người đoán đúng theo tỷ lệ stake, sau khi trừ house cut. Nếu không ai đoán
/// đúng, toàn bộ pool được hoàn lại cho người cược (không sung công quỹ - xem plan D7).
/// </summary>
internal sealed class GradeRacePredictionsHandler(
    IPredictionRepository predictions,
    IPredictionConfigRepository configs,
    IPredictionRewardRepository rewards,
    IWalletRepository wallets,
    IUnitOfWork unitOfWork) : ICommandHandler<GradeRacePredictionsCommand, GradeRacePredictionsResultDto>
{
    public async Task<Result<GradeRacePredictionsResultDto>> Handle(
        GradeRacePredictionsCommand command, CancellationToken cancellationToken)
    {
        var racePredictions = await predictions.GetByRaceIdAsync(command.RaceId, cancellationToken);
        if (racePredictions.Count == 0)
            return Result.Failure<GradeRacePredictionsResultDto>(PredictionErrors.NoPredictionsForRace);

        // Idempotent guard: chỉ xử lý các cược chưa được chấm. Nếu Grade được gọi lần 2
        // (vd retry sau lỗi mạng), các prediction đã Correct/Wrong/Refunded sẽ tự bỏ qua -
        // tránh trừ/cộng ví 2 lần cho cùng 1 cược.
        var pending = racePredictions.Where(p => p.Status == PredictionStatus.Submitted).ToList();
        if (pending.Count == 0)
        {
            return new GradeRacePredictionsResultDto(
                command.RaceId, command.WinningHorseId, racePredictions.Count,
                0, 0, 0, 0, 0m, 0m, 0m);
        }

        var config = await configs.GetActiveByRaceIdAsync(command.RaceId, cancellationToken);
        var houseCutPercent = config?.HouseCutPercent ?? 0m;

        var walletList = await wallets.GetBySpectatorIdsAsync(
            pending.Select(p => p.SpectatorUserId).Distinct(), cancellationToken);
        var walletsBySpectator = walletList.ToDictionary(w => w.SpectatorUserId);

        var totalPool = pending.Sum(p => p.StakeAmount);
        var winners = pending.Where(p => p.PredictedWinnerHorseId == command.WinningHorseId).ToList();
        var winningPool = winners.Sum(p => p.StakeAmount);

        var correctCount = 0;
        var wrongCount = 0;
        var refundedCount = 0;
        var rewardCreatedCount = 0;
        decimal houseCut;
        decimal distributablePool;

        if (winningPool > 0)
        {
            houseCut = Math.Round(totalPool * houseCutPercent, 2, MidpointRounding.AwayFromZero);
            distributablePool = totalPool - houseCut;

            var distributed = 0m;
            foreach (var prediction in winners)
            {
                if (!walletsBySpectator.TryGetValue(prediction.SpectatorUserId, out var wallet))
                    continue; // không nên xảy ra (mọi spectator đều có ví) - bỏ qua an toàn

                // Làm tròn xuống (truncate) từng người để tổng chia ra không bao giờ vượt distributablePool;
                // phần dư do làm tròn được cộng vào house cut (mục 9 trong plan), không chia thêm cho ai.
                var rawPayout = prediction.StakeAmount / winningPool * distributablePool;
                var payout = Math.Floor(rawPayout * 100m) / 100m;
                distributed += payout;

                wallet.Credit(payout);
                prediction.Grade(correct: true, payout);
                correctCount++;

                var betWonTx = WalletTransaction.Record(
                    wallet.Id, WalletTransactionType.BetWon, payout, wallet.Balance,
                    prediction.Id, $"Thắng dự đoán race {command.RaceId}");
                wallets.AddTransaction(betWonTx);

                if (config is not null && !await rewards.ExistsForPredictionAsync(prediction.Id, cancellationToken))
                {
                    var reward = PredictionReward.Grant(
                        prediction.Id, prediction.SpectatorUserId, config.RewardType, payout);
                    rewards.Add(reward);
                    rewardCreatedCount++;
                }
            }

            // Phần dư do làm tròn xuống từng người thắng: giữ lại làm house cut, không hoàn cho ai.
            houseCut += distributablePool - distributed;

            foreach (var prediction in pending.Except(winners))
            {
                prediction.Grade(correct: false, payoutAmount: 0m);
                wrongCount++;
            }
        }
        else
        {
            // Không ai đoán đúng: hoàn tiền toàn bộ, không sung công quỹ.
            houseCut = 0m;
            distributablePool = totalPool;

            foreach (var prediction in pending)
            {
                if (!walletsBySpectator.TryGetValue(prediction.SpectatorUserId, out var wallet))
                    continue;

                wallet.Credit(prediction.StakeAmount);
                prediction.Refund();
                refundedCount++;

                var refundTx = WalletTransaction.Record(
                    wallet.Id, WalletTransactionType.BetRefunded, prediction.StakeAmount, wallet.Balance,
                    prediction.Id, $"Hoàn điểm dự đoán race {command.RaceId} - không ai đoán đúng");
                wallets.AddTransaction(refundTx);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new GradeRacePredictionsResultDto(
            command.RaceId, command.WinningHorseId, pending.Count,
            correctCount, wrongCount, refundedCount, rewardCreatedCount,
            totalPool, houseCut, distributablePool);
    }
}
