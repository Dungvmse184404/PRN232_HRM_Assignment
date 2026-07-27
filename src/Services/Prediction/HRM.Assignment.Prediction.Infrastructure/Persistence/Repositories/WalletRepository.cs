using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class WalletRepository(PredictionDbContext context) : IWalletRepository
{
    public Task<SpectatorWallet?> GetBySpectatorIdAsync(Guid spectatorUserId, CancellationToken cancellationToken = default) =>
        context.SpectatorWallets.FirstOrDefaultAsync(x => x.SpectatorUserId == spectatorUserId, cancellationToken);

    public Task<List<SpectatorWallet>> GetBySpectatorIdsAsync(
        IEnumerable<Guid> spectatorUserIds, CancellationToken cancellationToken = default) =>
        context.SpectatorWallets.Where(x => spectatorUserIds.Contains(x.SpectatorUserId)).ToListAsync(cancellationToken);

    public async Task<SpectatorWallet> GetOrCreateBySpectatorIdAsync(
        Guid spectatorUserId, decimal initialBalance, CancellationToken cancellationToken = default)
    {
        var existing = await GetBySpectatorIdAsync(spectatorUserId, cancellationToken);
        if (existing is not null)
            return existing;

        var wallet = SpectatorWallet.Open(spectatorUserId, initialBalance);
        context.SpectatorWallets.Add(wallet);
        context.WalletTransactions.Add(WalletTransaction.Record(
            wallet.Id, WalletTransactionType.InitialGrant, initialBalance, wallet.Balance,
            note: "Cấp ví điểm ảo ban đầu (fallback lazy-create - xem PREDICTION_BETTING_PLAN.md)"));

        return wallet;
    }

    public void Add(SpectatorWallet wallet) => context.SpectatorWallets.Add(wallet);

    public void AddTransaction(WalletTransaction transaction) => context.WalletTransactions.Add(transaction);
}
