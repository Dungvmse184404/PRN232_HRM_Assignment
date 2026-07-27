using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Application.Features.Admin.CancelRacePredictions;

internal sealed class CancelRacePredictionsHandler(
    IPredictionRepository predictions,
    IWalletRepository wallets,
    IUnitOfWork unitOfWork) : ICommandHandler<CancelRacePredictionsCommand, CancelRacePredictionsResultDto>
{
    public async Task<Result<CancelRacePredictionsResultDto>> Handle(
        CancelRacePredictionsCommand command, CancellationToken cancellationToken)
    {
        var racePredictions = await predictions.GetByRaceIdAsync(command.RaceId, cancellationToken);

        // Idempotent guard giống GradeRacePredictionsHandler: chỉ hoàn cược đang Submitted,
        // tránh hoàn 2 lần nếu action này được gọi lại (vd double-click / retry).
        var pending = racePredictions.Where(p => p.Status == PredictionStatus.Submitted).ToList();
        if (pending.Count == 0)
            return new CancelRacePredictionsResultDto(command.RaceId, 0, 0m);

        var walletList = await wallets.GetBySpectatorIdsAsync(
            pending.Select(p => p.SpectatorUserId).Distinct(), cancellationToken);
        var walletsBySpectator = walletList.ToDictionary(w => w.SpectatorUserId);

        var refundedCount = 0;
        var totalRefunded = 0m;

        foreach (var prediction in pending)
        {
            if (!walletsBySpectator.TryGetValue(prediction.SpectatorUserId, out var wallet))
                continue;

            wallet.Credit(prediction.StakeAmount);
            prediction.Refund();
            refundedCount++;
            totalRefunded += prediction.StakeAmount;

            var refundTx = WalletTransaction.Record(
                wallet.Id, WalletTransactionType.BetRefunded, prediction.StakeAmount, wallet.Balance,
                prediction.Id, $"Hoàn điểm dự đoán race {command.RaceId} - race bị hủy");
            wallets.AddTransaction(refundTx);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CancelRacePredictionsResultDto(command.RaceId, refundedCount, totalRefunded);
    }
}
