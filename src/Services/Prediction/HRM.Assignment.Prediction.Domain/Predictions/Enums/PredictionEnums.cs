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
    Wrong = 2
}

public enum RewardStatus : short
{
    Pending = 0,
    Notified = 1,
    Paid = 2
}
