namespace HRM.Assignment.Prediction.Infrastructure.Ai;

/// <summary>
/// One AI backend in the relay chain. Order in <see cref="AiRelayOptions.Providers"/> = priority
/// (first Enabled = primary). Change primary by reordering / toggling Enabled - no code change.
/// Ported (trimmed) from FengDeskAI - feed-direct forecasting drops vision/tools.
/// </summary>
public sealed class AiProviderConfig
{
    /// <summary>Friendly name for logs (e.g. "ollama-local", "ollama-remote").</summary>
    public string Name { get; set; } = "provider";

    /// <summary>Wire format: "Ollama" (/api/chat). Only Ollama is supported here.</summary>
    public string Type { get; set; } = "Ollama";

    public bool Enabled { get; set; } = true;

    public string BaseUrl { get; set; } = "";
    public string ChatPath { get; set; } = "/api/chat";

    /// <summary>Optional API key header (blank for local Ollama). Sent raw unless header is "Authorization" (then "Bearer {key}").</summary>
    public string? ApiKey { get; set; }
    public string ApiKeyHeader { get; set; } = "Authorization";

    /// <summary>Model name. Blank -> use the model the caller passed in.</summary>
    public string Model { get; set; } = "";

    public int TimeoutSeconds { get; set; } = 90;

    // Ollama-only knobs.
    public int NumCtx { get; set; }
    public string? KeepAlive { get; set; }

    /// <summary>Absolute endpoint = BaseUrl + ChatPath (avoids relative-path traps overwriting BaseUrl path).</summary>
    public string ChatUrl => $"{BaseUrl.TrimEnd('/')}/{ChatPath.TrimStart('/')}";
}

/// <summary>
/// AI relay chain (section "Ai:Relay"): try providers in order until one succeeds. No caller needs
/// to know there are multiple backends. Used via <c>RelayChatClient</c>.
/// </summary>
public sealed class AiRelayOptions
{
    public const string SectionName = "Ai:Relay";

    public List<AiProviderConfig> Providers { get; set; } = new();
}
