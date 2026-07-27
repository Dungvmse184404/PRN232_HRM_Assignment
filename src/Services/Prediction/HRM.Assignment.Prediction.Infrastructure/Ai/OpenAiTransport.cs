using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using HRM.Assignment.Prediction.Application.Common.Ai;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Prediction.Infrastructure.Ai;

/// <summary>
/// OpenAI-compatible <c>POST /chat/completions</c> transport (Groq, DeepSeek, OpenRouter, Together…).
/// Trimmed for feed-direct forecasting: text-only, no tools, non-stream. Cloud providers ignore the
/// caller's Ollama model name, so <see cref="AiProviderConfig.Model"/> is used when set. Bearer auth
/// is applied by <c>RelayChatClient</c> (ApiKeyHeader=Authorization).
/// </summary>
internal sealed class OpenAiTransport(ILogger<OpenAiTransport> logger) : IAiChatTransport
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public string Type => "OpenAiCompatible";

    private const int MaxTransientRetries = 1;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(400);

    private static bool IsTransient(Exception ex, CancellationToken ct)
        => !ct.IsCancellationRequested
           && ex is HttpRequestException or IOException or SocketException or OperationCanceledException;

    private sealed class AiEndpointDownException(string message) : Exception(message);

    public async Task<AiChatCompletion> CompleteAsync(
        HttpClient http, AiProviderConfig cfg, string model,
        IReadOnlyList<AiChatMessage> messages, AiCompletionOptions? options, CancellationToken ct)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await SendOnceAsync(http, cfg, model, messages, options, ct);
            }
            catch (Exception ex) when (attempt <= MaxTransientRetries && IsTransient(ex, ct))
            {
                logger.LogWarning(ex, "[OpenAI] Transient error (try {Attempt}/{Max}) - retrying.",
                    attempt, MaxTransientRetries);
                await Task.Delay(RetryDelay, ct);
            }
        }
    }

    private async Task<AiChatCompletion> SendOnceAsync(
        HttpClient http, AiProviderConfig cfg, string model,
        IReadOnlyList<AiChatMessage> messages, AiCompletionOptions? options, CancellationToken ct)
    {
        // Cloud không hiểu tên model Ollama → luôn ưu tiên model cấu hình của provider này.
        var effectiveModel = string.IsNullOrWhiteSpace(cfg.Model) ? model : cfg.Model;

        var payload = new OpenAiRequest
        {
            Model = effectiveModel,
            Messages = messages.Select(m => new OpenAiMessage { Role = m.Role, Content = m.Content }).ToList(),
            Temperature = options?.Temperature,
            ResponseFormat = options?.JsonMode == true ? new OpenAiResponseFormat { Type = "json_object" } : null,
            Stream = false,
        };

        logger.LogInformation("[OpenAI] POST {Url} model={Model} ({Count} msgs, json={Json}).",
            cfg.ChatUrl, effectiveModel, payload.Messages.Count, options?.JsonMode == true);

        using var request = new HttpRequestMessage(HttpMethod.Post, cfg.ChatUrl)
        {
            Content = JsonContent.Create(payload, options: JsonOptions),
        };
        using var resp = await http.SendAsync(request, HttpCompletionOption.ResponseContentRead, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync(ct);
            var preview = err.Length > 300 ? err[..300] : err;
            logger.LogWarning("[OpenAI] HTTP {Status} - not retrying, relay falls over. {Err}", resp.StatusCode, preview);
            throw new AiEndpointDownException($"OpenAI-compatible returned HTTP {(int)resp.StatusCode}.");
        }

        var body = await resp.Content.ReadFromJsonAsync<OpenAiResponse>(JsonOptions, ct);
        var choice = body?.Choices?.FirstOrDefault();
        if (choice?.Message is null)
            throw new InvalidOperationException("OpenAI-compatible returned an empty body.");

        var content = choice.Message.Content ?? string.Empty;
        if (string.IsNullOrEmpty(content))
            throw new InvalidOperationException("OpenAI-compatible returned an empty message.");

        return new AiChatCompletion(content, body!.Model ?? effectiveModel);
    }

    // ── Wire format (OpenAI /chat/completions) ─────────────────────────────────
    private sealed class OpenAiRequest
    {
        [JsonPropertyName("model")] public string Model { get; init; } = string.Empty;
        [JsonPropertyName("messages")] public List<OpenAiMessage> Messages { get; init; } = new();

        [JsonPropertyName("temperature")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Temperature { get; init; }

        [JsonPropertyName("response_format")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public OpenAiResponseFormat? ResponseFormat { get; init; }

        [JsonPropertyName("stream")] public bool Stream { get; init; }
    }

    private sealed class OpenAiResponseFormat
    {
        [JsonPropertyName("type")] public string Type { get; init; } = "text";
    }

    private sealed class OpenAiMessage
    {
        [JsonPropertyName("role")] public string Role { get; init; } = string.Empty;
        [JsonPropertyName("content")] public string Content { get; init; } = string.Empty;
    }

    private sealed class OpenAiResponse
    {
        [JsonPropertyName("model")] public string? Model { get; init; }
        [JsonPropertyName("choices")] public List<OpenAiChoice>? Choices { get; init; }
    }

    private sealed class OpenAiChoice
    {
        [JsonPropertyName("message")] public OpenAiRespMessage? Message { get; init; }
    }

    private sealed class OpenAiRespMessage
    {
        [JsonPropertyName("content")] public string? Content { get; init; }
    }
}
