namespace HRM.Assignment.Prediction.Application.Common.Options;

/// <summary>
/// AI win-probability forecast settings (section "Forecast"). Controls cache lifetime, the house
/// margin folded into suggested odds, the prompt version tag (for A/B-ing prompt changes) and the
/// default Ollama model requested from the relay.
/// </summary>
public sealed class ForecastOptions
{
    public const string SectionName = "Forecast";

    /// <summary>How long a generated forecast is reused before a new one is allowed. Default 15 min.</summary>
    public int CacheTtlMinutes { get; init; } = 15;

    /// <summary>House cut folded into suggested odds (0.10 = 10%). Default 0.10.</summary>
    public decimal OddsMargin { get; init; } = 0.10m;

    /// <summary>Prompt version tag stored with each forecast. Default "v1".</summary>
    public string PromptVersion { get; init; } = "v1";

    /// <summary>Ollama model name requested from the relay. Default "qwen3.5:latest".</summary>
    public string DefaultModel { get; init; } = "qwen3.5:latest";

    /// <summary>Sampling temperature for the forecast call. Thấp = ổn định/deterministic hơn. Default 0.2.</summary>
    public double Temperature { get; init; } = 0.2;

    /// <summary>Bật/tắt "thinking" của model (Ollama "think"). null = theo mặc định model. Default false
    /// để model nhỏ không chôn câu trả lời JSON trong thinking block.</summary>
    public bool? Think { get; init; } = false;

    /// <summary>Ép output JSON (Ollama "format":"json"). Nên để true - forecast cần JSON có cấu trúc. Default true.</summary>
    public bool JsonMode { get; init; } = true;
}
