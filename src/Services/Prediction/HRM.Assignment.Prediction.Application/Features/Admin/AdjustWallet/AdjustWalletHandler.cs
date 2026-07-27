using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Predictions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Application.Features.Admin.AdjustWallet;

internal sealed class AdjustWalletHandler(
    IWalletRepository wallets,
    IUnitOfWork unitOfWork) : ICommandHandler<AdjustWalletCommand, WalletDto>
{
    public async Task<Result<WalletDto>> Handle(AdjustWalletCommand command, CancellationToken cancellationToken)
    {
        if (command.Amount == 0)
            return Result.Failure<WalletDto>(PredictionErrors.InvalidAdjustmentAmount);

        var wallet = await wallets.GetBySpectatorIdAsync(command.SpectatorUserId, cancellationToken);
        if (wallet is null)
        {
            // Chưa có ví (vd user đăng ký trước khi tính năng này tồn tại) - tự tạo mới, balance=0
            // rồi áp dụng điều chỉnh, thay vì bắt Admin làm 2 bước.
            wallet = SpectatorWallet.Open(command.SpectatorUserId, 0m);
            wallets.Add(wallet);
        }

        if (command.Amount > 0)
        {
            wallet.Credit(command.Amount);
        }
        else
        {
            if (!wallet.HasSufficientBalance(-command.Amount))
                return Result.Failure<WalletDto>(PredictionErrors.InsufficientBalance);

            wallet.Debit(-command.Amount);
        }

        var transaction = WalletTransaction.Record(
            wallet.Id, WalletTransactionType.AdminAdjustment, command.Amount, wallet.Balance,
            relatedPredictionId: null, note: command.Note);

        wallets.AddTransaction(transaction);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new WalletDto(wallet.Id, wallet.SpectatorUserId, wallet.Balance, wallet.CreatedAtUtc, wallet.UpdatedAtUtc);
    }
}
