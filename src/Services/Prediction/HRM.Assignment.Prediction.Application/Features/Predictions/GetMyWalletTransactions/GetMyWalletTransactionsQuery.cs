using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Predictions.GetMyWalletTransactions;

/// <summary>Spectator xem lịch sử giao dịch ví của mình (FR-41).</summary>
public sealed record GetMyWalletTransactionsQuery : IQuery<IReadOnlyList<WalletTransactionDto>>;

internal sealed class GetMyWalletTransactionsHandler(
    IWalletQueries queries,
    ICurrentUser currentUser) : IQueryHandler<GetMyWalletTransactionsQuery, IReadOnlyList<WalletTransactionDto>>
{
    public async Task<Result<IReadOnlyList<WalletTransactionDto>>> Handle(
        GetMyWalletTransactionsQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } spectatorUserId)
            return Result.Failure<IReadOnlyList<WalletTransactionDto>>(Error.Unauthorized("Cần đăng nhập."));

        var transactions = await queries.GetMyTransactionsAsync(spectatorUserId, cancellationToken);
        return Result.Success(transactions);
    }
}
