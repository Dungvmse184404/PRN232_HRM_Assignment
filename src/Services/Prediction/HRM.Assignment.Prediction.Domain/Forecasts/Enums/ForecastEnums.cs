namespace HRM.Assignment.Prediction.Domain.Forecasts.Enums;

// Stored as smallint, matching the rest of the Prediction service.

/// <summary>Lifecycle of an AI win-probability forecast for a race.</summary>
public enum ForecastStatus : short
{
    /// <summary>Created but not yet populated with AI results.</summary>
    Draft = 0,
    /// <summary>AI returned valid, normalized probabilities.</summary>
    Published = 1,
    /// <summary>AI call or parsing failed - kept for audit, not usable.</summary>
    Failed = 2
}
