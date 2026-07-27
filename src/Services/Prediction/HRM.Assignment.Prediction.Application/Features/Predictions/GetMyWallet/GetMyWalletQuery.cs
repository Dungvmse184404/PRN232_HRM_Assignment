using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.GetMyWallet;

/// <summary>Spectator xem số dư ví điểm ảo của mình (FR-41).</summary>
public sealed record GetMyWalletQuery : IQuery<WalletDto>;

internal sealed class GetMyWalletHandler(
    IWalletRepository wallets,
    IOptions<WalletOptions> walletOptions,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IQueryHandler<GetMyWalletQuery, WalletDto>
{
    public async Task<Result<WalletDto>> Handle(GetMyWalletQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } spectatorUserId)
            return Result.Failure<WalletDto>(Error.Unauthorized("Cần đăng nhập."));

        // Fallback: nếu chưa có ví (đăng ký từ trước khi có tính năng ví, hoặc consumer lỗi),
        // tự tạo với số dư mặc định thay vì bắt spectator gặp lỗi Wallet.NotFound (xem plan).
        var wallet = await wallets.GetOrCreateBySpectatorIdAsync(
            spectatorUserId, walletOptions.Value.InitialBalance, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new WalletDto(wallet.Id, wallet.SpectatorUserId, wallet.Balance, wallet.CreatedAtUtc, wallet.UpdatedAtUtc);
    }
}
