using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Prediction.Domain.Predictions;

/// <summary>
/// Ví điểm ảo của 1 spectator, dùng để đặt cược (FR-37/38/41). Không phải tiền thật -
/// không cần payment gateway. SpectatorUserId là cross-service ref sang Identity.
/// Balance không bao giờ được âm - mọi thay đổi phải qua Debit/Credit.
/// </summary>
public sealed class SpectatorWallet : AggregateRoot<Guid>
{
    public Guid SpectatorUserId { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private SpectatorWallet() { }

    private SpectatorWallet(Guid id, Guid spectatorUserId, decimal initialBalance) : base(id)
    {
        SpectatorUserId = spectatorUserId;
        Balance = initialBalance;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    /// <summary>Mở ví mới cho 1 spectator, thường được gọi khi user đăng ký (FR-37).</summary>
    public static SpectatorWallet Open(Guid spectatorUserId, decimal initialBalance) =>
        new(Guid.NewGuid(), spectatorUserId, initialBalance);

    public bool HasSufficientBalance(decimal amount) => Balance >= amount;

    /// <summary>Trừ tiền (đặt cược). Gọi <see cref="HasSufficientBalance"/> trước để tránh throw.</summary>
    public void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Số tiền trừ phải > 0.");
        if (Balance < amount)
            throw new InvalidOperationException("Số dư ví không đủ.");

        Balance -= amount;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>Cộng tiền (thắng cược / hoàn tiền / admin cấp thêm).</summary>
    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Số tiền cộng phải > 0.");

        Balance += amount;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
