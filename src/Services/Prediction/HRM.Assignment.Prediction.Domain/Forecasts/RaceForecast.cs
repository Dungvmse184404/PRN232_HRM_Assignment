using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Prediction.Domain.Forecasts.Enums;

namespace HRM.Assignment.Prediction.Domain.Forecasts;

/// <summary>Raw per-horse probability the AI returned, before normalization.</summary>
public readonly record struct ForecastHorseResult(Guid HorseId, decimal WinProbability, string? Reasoning);

/// <summary>
/// An AI-generated win-probability forecast for a race (feed-direct Ollama). RaceId is a
/// cross-service ref to Racing. The aggregate owns the per-horse rows and is responsible for the
/// business rule that probabilities are normalized (sum to 1) and suggested odds are derived from
/// them - so that logic is unit-testable without any infrastructure.
/// </summary>
public sealed class RaceForecast : AggregateRoot<Guid>
{
    private readonly List<RaceForecastHorse> _horses = new();

    public Guid RaceId { get; private set; }
    public string Model { get; private set; } = default!;
    public string PromptVersion { get; private set; } = default!;
    public ForecastStatus Status { get; private set; }
    public DateTime GeneratedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public string? RawResponse { get; private set; }

    public IReadOnlyCollection<RaceForecastHorse> Horses => _horses.AsReadOnly();

    private RaceForecast() { }

    private RaceForecast(Guid id, Guid raceId, string model, string promptVersion, DateTime expiresAtUtc) : base(id)
    {
        RaceId = raceId;
        Model = model;
        PromptVersion = promptVersion;
        Status = ForecastStatus.Draft;
        GeneratedAtUtc = DateTime.UtcNow;
        ExpiresAtUtc = expiresAtUtc;
    }

    public static RaceForecast Create(Guid raceId, string model, string promptVersion, TimeSpan cacheTtl) =>
        new(Guid.NewGuid(), raceId, model, promptVersion, DateTime.UtcNow.Add(cacheTtl));

    public bool IsExpired(DateTime nowUtc) => nowUtc >= ExpiresAtUtc;

    /// <summary>
    /// Normalizes the AI probabilities so they sum to 1, derives suggested odds, and marks the
    /// forecast Published. Negative probabilities are clamped to 0; if every probability is 0 the
    /// field is treated as a uniform prior. <paramref name="oddsMargin"/> is the house cut folded
    /// into the odds (e.g. 0.10 -> odds = 0.90 / p).
    /// </summary>
    public void Publish(IReadOnlyList<ForecastHorseResult> results, decimal oddsMargin, string rawResponse)
    {
        _horses.Clear();

        var clamped = results
            .Select(r => (r.HorseId, P: r.WinProbability < 0m ? 0m : r.WinProbability, r.Reasoning))
            .ToList();

        var total = clamped.Sum(x => x.P);
        var count = clamped.Count;

        foreach (var x in clamped)
        {
            var normalized = total > 0m
                ? x.P / total
                : (count > 0 ? 1m / count : 0m);

            var odds = normalized > 0m
                ? Math.Round((1m - oddsMargin) / normalized, 2, MidpointRounding.AwayFromZero)
                : 0m;

            _horses.Add(RaceForecastHorse.Create(
                Id, x.HorseId, Math.Round(normalized, 4, MidpointRounding.AwayFromZero), x.Reasoning, odds));
        }

        RawResponse = rawResponse;
        Status = ForecastStatus.Published;
    }

    /// <summary>The AI call or its parsing failed - keep the raw payload for audit, mark unusable.</summary>
    public void MarkFailed(string? rawResponse)
    {
        RawResponse = rawResponse;
        Status = ForecastStatus.Failed;
    }
}
