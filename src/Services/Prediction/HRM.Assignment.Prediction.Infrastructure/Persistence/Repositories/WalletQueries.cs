using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;

internal sealed class WalletQueries(PredictionDbContext context) : IWalletQueries
{
    public async Task<WalletDto?> GetMyWalletAsync(Guid spectatorUserId, CancellationToken cancellationToken = default)
    {
        var wallet = await context.SpectatorWallets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SpectatorUserId == spectatorUserId, cancellationToken);

        return wallet is null
            ? null
            : new WalletDto(wallet.Id, wallet.SpectatorUserId, wallet.Balance, wallet.CreatedAtUtc, wallet.UpdatedAtUtc);
    }

    public async Task<IReadOnlyList<WalletTransactionDto>> GetMyTransactionsAsync(
        Guid spectatorUserId, CancellationToken cancellationToken = default)
    {
        var wallet = await context.SpectatorWallets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SpectatorUserId == spectatorUserId, cancellationToken);

        if (wallet is null)
            return Array.Empty<WalletTransactionDto>();

        var transactions = await context.WalletTransactions
            .AsNoTracking()
            .Where(x => x.WalletId == wallet.Id)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return transactions.Select(t => new WalletTransactionDto(
            t.Id, (short)t.Type, t.Type.ToString(), t.Amount, t.BalanceAfter,
            t.RelatedPredictionId, t.Note, t.CreatedAtUtc)).ToList();
    }
}
