namespace HRM.Assignment.Prediction.Domain.Predictions.Enums;

// Enums of the Prediction service. Stored as smallint (design §5).

public enum RewardType : short
{
    Points = 0,
    Voucher = 1,
    Cash = 2
}

public enum PredictionStatus : short
{
    Submitted = 0,
    Correct = 1,
    Wrong = 2,
    /// <summary>Cược được hoàn tiền: không ai đoán đúng, hoặc race bị hủy sau khi đã có cược.</summary>
    Refunded = 3
}

public enum RewardStatus : short
{
    Pending = 0,
    Notified = 1,
    Paid = 2
}

/// <summary>Loại giao dịch trên <c>SpectatorWallet</c> (append-only ledger).</summary>
public enum WalletTransactionType : short
{
    /// <summary>Cấp ví ban đầu khi user đăng ký với role Spectator.</summary>
    InitialGrant = 0,
    /// <summary>Trừ điểm khi đặt cược.</summary>
    BetPlaced = 1,
    /// <summary>Cộng điểm thắng cược (parimutuel payout).</summary>
    BetWon = 2,
    /// <summary>Hoàn điểm cược (không ai thắng / race bị hủy).</summary>
    BetRefunded = 3,
    /// <summary>Admin điều chỉnh số dư thủ công (seed/hỗ trợ vận hành).</summary>
    AdminAdjustment = 4
}
