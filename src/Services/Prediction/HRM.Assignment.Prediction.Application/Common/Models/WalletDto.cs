namespace HRM.Assignment.Prediction.Application.Common.Models;

/// <summary>Số dư ví điểm ảo của spectator (FR-41).</summary>
public sealed record WalletDto(
    Guid Id,
    Guid SpectatorUserId,
    decimal Balance,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

/// <summary>Một dòng lịch sử giao dịch ví (FR-41).</summary>
public sealed record WalletTransactionDto(
    Guid Id,
    short Type,
    string TypeName,
    decimal Amount,
    decimal BalanceAfter,
    Guid? RelatedPredictionId,
    string? Note,
    DateTime CreatedAtUtc);
