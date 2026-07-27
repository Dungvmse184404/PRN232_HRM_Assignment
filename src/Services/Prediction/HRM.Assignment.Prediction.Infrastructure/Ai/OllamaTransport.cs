using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using HRM.Assignment.Prediction.Application.Common.Ai;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Prediction.Infrastructure.Ai;

/// <summary>
/// Ollama <c>POST /api/chat</c> transport (non-streaming, feed-direct). Trimmed port from FengDeskAI:
/// no tools, no vision, no NDJSON streaming - the forecast is one prompt in, one JSON blob out.
/// Retries only transient connection faults; HTTP non-success is decisive (relay falls to next).
/// </summary>
internal sealed class OllamaTransport(ILogger<OllamaTransport> logger) : IAiChatTransport
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public string Type => "Ollama";

    private const int MaxTransientRetries = 1;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(400);

    private static bool IsTransient(Exception ex, CancellationToken ct)
        => !ct.IsCancellationRequested
           && ex is HttpRequestException or IOException or SocketException or OperationCanceledException;

    /// <summary>Endpoint returned HTTP non-success (offline/server error) - do NOT retry, let relay fall over.</summary>
    private sealed class AiEndpointDownException(string message) : Exception(message);

    public async Task<AiChatCompletion> CompleteAsync(
        HttpClient http, AiProviderConfig cfg, string model,
        IReadOnlyList<AiChatMessage> messages, AiCompletionOptions? options, CancellationToken ct)
    {
        // Per-provider model is authoritative (mỗi provider có model riêng); caller model chỉ là fallback.
        var effectiveModel = !string.IsNullOrWhiteSpace(cfg.Model) ? cfg.Model : model;

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await SendOnceAsync(http, cfg, effectiveModel, messages, options, ct);
            }
            catch (Exception ex) when (attempt <= MaxTransientRetries && IsTransient(ex, ct))
            {
                logger.LogWarning(ex, "[Ollama] Transient connection error (try {Attempt}/{Max}) - retrying.",
                    attempt, MaxTransientRetries);
                await Task.Delay(RetryDelay, ct);
            }
        }
    }

    private async Task<AiChatCompletion> SendOnceAsync(
        HttpClient http, AiProviderConfig cfg, string model,
        IReadOnlyList<AiChatMessage> messages, AiCompletionOptions? options, CancellationToken ct)
    {
        var payload = new OllamaChatRequest
        {
            Model = model,
            Stream = false,
            KeepAlive = string.IsNullOrWhiteSpace(cfg.KeepAlive) ? null : cfg.KeepAlive,
            Messages = messages.Select(m => new OllamaMessage { Role = m.Role, Content = m.Content }).ToList(),
            Format = options?.JsonMode == true ? "json" : null,
            Think = options?.Think,
            Options = BuildOptions(cfg, options),
        };

        logger.LogInformation("[Ollama] POST {Url} model={Model} ({Count} msgs, json={Json}).",
            cfg.ChatUrl, model, payload.Messages.Count, options?.JsonMode == true);

        using var request = new HttpRequestMessage(HttpMethod.Post, cfg.ChatUrl)
        {
            Content = JsonContent.Create(payload, options: JsonOptions),
        };
        using var resp = await http.SendAsync(request, HttpCompletionOption.ResponseContentRead, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync(ct);
            var preview = err.Length > 200 ? err[..200] : err;
            logger.LogWarning("[Ollama] HTTP {Status} - not retrying, relay falls over. {Err}", resp.StatusCode, preview);
            throw new AiEndpointDownException($"Ollama returned HTTP {(int)resp.StatusCode}.");
        }

        var body = await resp.Content.ReadFromJsonAsync<OllamaChatResponse>(JsonOptions, ct);
        if (body?.Message is null)
            throw new InvalidOperationException("Ollama returned an empty body.");

        var content = body.Message.Content;
        if (string.IsNullOrEmpty(content) && !string.IsNullOrWhiteSpace(body.Message.Thinking))
        {
            logger.LogWarning("[Ollama] Content empty but thinking has text - using thinking as the answer.");
            content = body.Message.Thinking;
        }

        if (string.IsNullOrEmpty(content))
            throw new InvalidOperationException("Ollama returned an empty message.");

        return new AiChatCompletion(content, body.Model ?? model);
    }

    private static OllamaOptions? BuildOptions(AiProviderConfig cfg, AiCompletionOptions? options)
    {
        if (cfg.NumCtx <= 0 && options?.Temperature is null) return null;
        return new OllamaOptions
        {
            NumCtx = cfg.NumCtx > 0 ? cfg.NumCtx : null,
            Temperature = options?.Temperature,
        };
    }

    // ── Wire format (Ollama /api/chat) ─────────────────────────────────────────
    private sealed class OllamaChatRequest
    {
        public string Model { get; init; } = string.Empty;
        public bool Stream { get; init; }
        public List<OllamaMessage> Messages { get; init; } = new();

        [JsonPropertyName("keep_alive")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? KeepAlive { get; init; }

        [JsonPropertyName("format")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Format { get; init; }

        [JsonPropertyName("think")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? Think { get; init; }

        [JsonPropertyName("options")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public OllamaOptions? Options { get; init; }
    }

    private sealed class OllamaOptions
    {
        [JsonPropertyName("num_ctx")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? NumCtx { get; init; }

        [JsonPropertyName("temperature")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public double? Temperature { get; init; }
    }

    private sealed class OllamaMessage
    {
        public string Role { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;

        [JsonPropertyName("thinking")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Thinking { get; init; }
    }

    private sealed class OllamaChatResponse
    {
        public string? Model { get; init; }
        public OllamaMessage? Message { get; init; }

        [JsonPropertyName("done")]
        public bool Done { get; init; }
    }
}
