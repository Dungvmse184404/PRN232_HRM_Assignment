using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Prediction.Domain.Forecasts;

/// <summary>
/// One horse's AI-estimated win probability within a <see cref="RaceForecast"/>.
/// HorseId is a cross-service ref to Racing/Horse. <see cref="WinProbability"/> is 0..1 and
/// (across a forecast) normalized to sum to 1. <see cref="SuggestedOdds"/> is derived from it.
/// </summary>
public sealed class RaceForecastHorse : Entity<Guid>
{
    public Guid RaceForecastId { get; private set; }
    public Guid HorseId { get; private set; }
    public decimal WinProbability { get; private set; }
    public string? Reasoning { get; private set; }
    public decimal SuggestedOdds { get; private set; }

    private RaceForecastHorse() { }

    private RaceForecastHorse(Guid id, Guid raceForecastId, Guid horseId,
        decimal winProbability, string? reasoning, decimal suggestedOdds) : base(id)
    {
        RaceForecastId = raceForecastId;
        HorseId = horseId;
        WinProbability = winProbability;
        Reasoning = reasoning;
        SuggestedOdds = suggestedOdds;
    }

    internal static RaceForecastHorse Create(Guid raceForecastId, Guid horseId,
        decimal winProbability, string? reasoning, decimal suggestedOdds) =>
        new(Guid.NewGuid(), raceForecastId, horseId, winProbability, reasoning, suggestedOdds);
}
