namespace HRM.Assignment.Prediction.Application.Common.Ai;

/// <summary>Role of a message in the conversation - matches the LLM closed-set (Ollama/OpenAI).</summary>
public static class AiChatRoles
{
    public const string System = "system";
    public const string User = "user";
    public const string Assistant = "assistant";
}

/// <summary>A provider-neutral conversation message. Feed-direct forecasting only needs system+user.</summary>
public sealed record AiChatMessage(string Role, string Content);

/// <summary>One completion turn from the LLM.</summary>
public sealed record AiChatCompletion(string Content, string Model);

/// <summary>
/// Per-call tuning. For structured extraction (win-probability JSON) we want stable/deterministic
/// output: <see cref="JsonMode"/>=true forces JSON, <see cref="Think"/>=false stops small models
/// from burying the answer in a thinking block, low <see cref="Temperature"/> reduces variance.
/// </summary>
public sealed record AiCompletionOptions(
    double? Temperature = null,
    bool JsonMode = false,
    bool? Think = null);

/// <summary>
/// LLM conversation gateway (Ollama / OpenAI-compatible) - pure transport, holds no state.
/// Feed-direct by design: no tool calling. The relay implementation tries configured providers
/// in order until one succeeds.
/// </summary>
public interface IAiChatClient
{
    Task<AiChatCompletion> CompleteAsync(
        string model,
        IReadOnlyList<AiChatMessage> messages,
        AiCompletionOptions? options = null,
        CancellationToken ct = default);
}
