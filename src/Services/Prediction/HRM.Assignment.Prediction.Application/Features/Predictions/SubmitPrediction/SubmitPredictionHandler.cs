using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Application.Common.Options;
using HRM.Assignment.Prediction.Domain.Predictions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;
using Microsoft.Extensions.Options;
using PredictionEntity = HRM.Assignment.Prediction.Domain.Predictions.Prediction;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.SubmitPrediction;

internal sealed class SubmitPredictionHandler(
    IPredictionRepository predictions,
    IPredictionConfigRepository configs,
    IWalletRepository wallets,
    IOptions<WalletOptions> walletOptions,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<SubmitPredictionCommand, PredictionDto>
{
    public async Task<Result<PredictionDto>> Handle(SubmitPredictionCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } spectatorUserId)
            return Result.Failure<PredictionDto>(Error.Unauthorized("Cần đăng nhập để dự đoán."));

        var config = await configs.GetActiveByRaceIdAsync(command.RaceId, cancellationToken);
        if (config?.PredictionDeadline is { } deadline && DateTime.UtcNow > deadline)
            return Result.Failure<PredictionDto>(PredictionErrors.DeadlinePassed);

        if (config?.MinStake is { } minStake && command.StakeAmount < minStake)
            return Result.Failure<PredictionDto>(PredictionErrors.StakeBelowMinimum(minStake));

        if (config?.MaxStake is { } maxStake && command.StakeAmount > maxStake)
            return Result.Failure<PredictionDto>(PredictionErrors.StakeAboveMaximum(maxStake));

        var existing = await predictions.GetByRaceAndSpectatorAsync(command.RaceId, spectatorUserId, cancellationToken);
        if (existing is not null)
            return Result.Failure<PredictionDto>(PredictionErrors.AlreadyPredicted);

        // Fallback: nếu spectator chưa có ví (vd UserRegisteredConsumer chưa kịp chạy / lỗi lúc
        // đăng ký), tự tạo ví với số dư mặc định thay vì trả lỗi Wallet.NotFound (xem plan).
        var wallet = await wallets.GetOrCreateBySpectatorIdAsync(
            spectatorUserId, walletOptions.Value.InitialBalance, cancellationToken);

        if (!wallet.HasSufficientBalance(command.StakeAmount))
            return Result.Failure<PredictionDto>(PredictionErrors.InsufficientBalance);

        wallet.Debit(command.StakeAmount);

        var prediction = PredictionEntity.Submit(
            command.RaceId, spectatorUserId, command.PredictedWinnerHorseId, command.StakeAmount);

        var transaction = WalletTransaction.Record(
            wallet.Id, WalletTransactionType.BetPlaced, -command.StakeAmount, wallet.Balance,
            relatedPredictionId: prediction.Id, note: $"Dự đoán race {command.RaceId}");

        predictions.Add(prediction);
        wallets.AddTransaction(transaction);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(prediction);
    }

    internal static PredictionDto MapToDto(PredictionEntity p) => new(
        p.Id, p.RaceId, p.SpectatorUserId, p.PredictedWinnerHorseId, p.StakeAmount, p.PayoutAmount,
        (short)p.Status, p.Status.ToString(), p.CreatedAtUtc, p.LockedAtUtc);
}
