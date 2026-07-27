using System.Net.Http.Headers;
using HRM.Assignment.Prediction.Application.Common.Ai;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HRM.Assignment.Prediction.Infrastructure.Ai;

/// <summary>
/// LLM gateway with a relay chain: try each provider in <c>Ai:Relay:Providers</c> (order = priority)
/// until one succeeds. Callers don't know there are multiple backends. Trimmed port from FengDeskAI
/// (no vision/images filter) - feed-direct forecasting only.
/// </summary>
internal sealed class RelayChatClient(
    IHttpClientFactory httpFactory,
    IOptions<AiRelayOptions> options,
    IEnumerable<IAiChatTransport> transports,
    ILogger<RelayChatClient> logger) : IAiChatClient
{
    private readonly AiRelayOptions _options = options.Value;
    private readonly IReadOnlyDictionary<string, IAiChatTransport> _transports =
        transports.ToDictionary(t => t.Type, StringComparer.OrdinalIgnoreCase);

    public async Task<AiChatCompletion> CompleteAsync(
        string model, IReadOnlyList<AiChatMessage> messages,
        AiCompletionOptions? options = null, CancellationToken ct = default)
    {
        var candidates = _options.Providers
            .Where(p => p.Enabled && !string.IsNullOrWhiteSpace(p.BaseUrl))
            .ToList();

        if (candidates.Count == 0)
            throw new InvalidOperationException("No AI provider configured/enabled (Ai:Relay:Providers).");

        Exception? last = null;
        for (var i = 0; i < candidates.Count; i++)
        {
            var cfg = candidates[i];
            if (!_transports.TryGetValue(cfg.Type, out var transport))
            {
                logger.LogWarning("[AiRelay] Provider {Name} Type '{Type}' unknown - skipping.", cfg.Name, cfg.Type);
                continue;
            }
            try
            {
                var http = BuildClient(cfg);
                var result = await transport.CompleteAsync(http, cfg, model, messages, options, ct);
                if (i > 0)
                    logger.LogInformation("[AiRelay] Provider '{Name}' handled (fell over {Skipped} provider(s)).", cfg.Name, i);
                return result;
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                logger.LogWarning(ex, "[AiRelay] Provider '{Name}' failed -> next provider.", cfg.Name);
                last = ex;
            }
        }

        throw new InvalidOperationException(
            "All AI providers in the relay chain failed.", last);
    }

    private HttpClient BuildClient(AiProviderConfig cfg)
    {
        var http = httpFactory.CreateClient();
        http.Timeout = TimeSpan.FromSeconds(cfg.TimeoutSeconds > 0 ? cfg.TimeoutSeconds : 90);

        if (!string.IsNullOrWhiteSpace(cfg.ApiKey))
        {
            if (string.Equals(cfg.ApiKeyHeader, "Authorization", StringComparison.OrdinalIgnoreCase))
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", cfg.ApiKey);
            else
                http.DefaultRequestHeaders.TryAddWithoutValidation(cfg.ApiKeyHeader, cfg.ApiKey);
        }

        return http;
    }
}
