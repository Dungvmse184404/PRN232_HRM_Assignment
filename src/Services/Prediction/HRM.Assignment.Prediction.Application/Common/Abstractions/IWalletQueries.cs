using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface IWalletQueries
{
    Task<WalletDto?> GetMyWalletAsync(Guid spectatorUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WalletTransactionDto>> GetMyTransactionsAsync(
        Guid spectatorUserId, CancellationToken cancellationToken = default);
}
