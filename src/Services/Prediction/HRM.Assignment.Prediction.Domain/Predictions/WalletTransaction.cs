using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Prediction.Domain.Predictions.Enums;

namespace HRM.Assignment.Prediction.Domain.Predictions;

/// <summary>
/// Một dòng trong sổ cái (ledger) của <see cref="SpectatorWallet"/> - append-only, không sửa/xóa (FR-41).
/// WalletId là local FK; RelatedPredictionId liên kết tới Prediction nếu giao dịch phát sinh từ 1 lượt cược.
/// </summary>
public sealed class WalletTransaction : AggregateRoot<Guid>
{
    public Guid WalletId { get; private set; }
    public WalletTransactionType Type { get; private set; }
    /// <summary>Dương = cộng vào ví, âm = trừ khỏi ví.</summary>
    public decimal Amount { get; private set; }
    /// <summary>Số dư ví ngay sau giao dịch này (snapshot phục vụ audit).</summary>
    public decimal BalanceAfter { get; private set; }
    public Guid? RelatedPredictionId { get; private set; }
    public string? Note { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private WalletTransaction() { }

    private WalletTransaction(Guid id, Guid walletId, WalletTransactionType type, decimal amount,
        decimal balanceAfter, Guid? relatedPredictionId, string? note) : base(id)
    {
        WalletId = walletId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        RelatedPredictionId = relatedPredictionId;
        Note = note;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static WalletTransaction Record(Guid walletId, WalletTransactionType type, decimal amount,
        decimal balanceAfter, Guid? relatedPredictionId = null, string? note = null) =>
        new(Guid.NewGuid(), walletId, type, amount, balanceAfter, relatedPredictionId, note);
}
