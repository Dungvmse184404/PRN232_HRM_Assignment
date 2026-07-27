using HRM.Assignment.Prediction.Application.Common.Ai;

namespace HRM.Assignment.Prediction.Infrastructure.Ai;

/// <summary>
/// A transport that calls an LLM in one specific wire format (Ollama). Stateless - receives an
/// <see cref="HttpClient"/> (BaseAddress/Timeout/auth already set) + <see cref="AiProviderConfig"/>
/// per call, so one instance serves many providers of the same format. <c>RelayChatClient</c>
/// picks the transport by <see cref="Type"/>.
/// </summary>
internal interface IAiChatTransport
{
    /// <summary>Wire format handled - matches <see cref="AiProviderConfig.Type"/>.</summary>
    string Type { get; }

    Task<AiChatCompletion> CompleteAsync(
        HttpClient http,
        AiProviderConfig cfg,
        string model,
        IReadOnlyList<AiChatMessage> messages,
        AiCompletionOptions? options,
        CancellationToken ct);
}
