using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Ai;
using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Application.Common.Options;
using HRM.Assignment.Prediction.Domain.Forecasts;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HRM.Assignment.Prediction.Application.Features.Forecasts.GenerateRaceForecast;

/// <summary>
/// Feed-direct AI forecast: pull the race field from Racing, ask Ollama for win probabilities in one
/// prompt, normalize + persist. Reuses a cached forecast when fresh. Failed AI calls are persisted
/// (Status=Failed) for audit but surfaced as a failure result.
/// </summary>
internal sealed class GenerateRaceForecastHandler(
    IRaceForecastRepository forecasts,
    IRaceForecastDataClient raceData,
    IAiChatClient ai,
    IUnitOfWork unitOfWork,
    IOptions<ForecastOptions> forecastOptions,
    ILogger<GenerateRaceForecastHandler> logger)
    : ICommandHandler<GenerateRaceForecastCommand, RaceForecastDto>
{
    private readonly ForecastOptions _opts = forecastOptions.Value;

    public async Task<Result<RaceForecastDto>> Handle(
        GenerateRaceForecastCommand command, CancellationToken cancellationToken)
    {
        // 1. Cache reuse: a fresh, published forecast is returned as-is unless forced.
        var existing = await forecasts.GetLatestByRaceIdAsync(command.RaceId, cancellationToken);
        if (!command.ForceRegenerate
            && existing is { Status: Domain.Forecasts.Enums.ForecastStatus.Published }
            && !existing.IsExpired(DateTime.UtcNow))
        {
            // Generate is Admin-only, so odds are always included in the response.
            return Result.Success(ForecastMapper.ToDto(existing, includeOdds: true));
        }

        // 2. Pull the race field + season/jockey stats from Racing (gRPC).
        var data = await raceData.GetRaceForecastDataAsync(command.RaceId, cancellationToken);
        if (data is null)
            return Result.Failure<RaceForecastDto>(ForecastErrors.RaceDataUnavailable(command.RaceId));
        if (data.Horses.Count == 0)
            return Result.Failure<RaceForecastDto>(ForecastErrors.EmptyField);

        var model = string.IsNullOrWhiteSpace(_opts.DefaultModel) ? "qwen3.5:latest" : _opts.DefaultModel;
        var forecast = RaceForecast.Create(
            command.RaceId, model, _opts.PromptVersion, TimeSpan.FromMinutes(_opts.CacheTtlMinutes));

        // A previous forecast is replaced (keep one row per race).
        if (existing is not null) forecasts.Remove(existing);
        forecasts.Add(forecast);

        // 3. One prompt in, one JSON blob out.
        string raw;
        try
        {
            var messages = ForecastPrompt.Build(data);
            var completion = await ai.CompleteAsync(
                model, messages,
                new AiCompletionOptions(
                    Temperature: _opts.Temperature,
                    JsonMode: _opts.JsonMode,
                    Think: _opts.Think),
                cancellationToken);
            raw = completion.Content;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "AI relay failed for race {RaceId}.", command.RaceId);
            forecast.MarkFailed(rawResponse: null);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<RaceForecastDto>(ForecastErrors.AiUnavailable);
        }

        // 4. Parse + reconcile against the actual field, then normalize inside the aggregate.
        if (!ForecastResponseParser.TryParse(raw, out var parsed))
        {
            forecast.MarkFailed(raw);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<RaceForecastDto>(ForecastErrors.AiUnparseable);
        }

        var byId = parsed
            .GroupBy(p => p.HorseId)
            .ToDictionary(g => g.Key, g => g.First());

        // Every horse in the field gets a row; hallucinated ids are dropped, missing ones default to 0.
        var reconciled = data.Horses
            .Select(h => byId.TryGetValue(h.HorseId, out var r)
                ? new ForecastHorseResult(h.HorseId, r.WinProbability, r.Reasoning)
                : new ForecastHorseResult(h.HorseId, 0m, null))
            .ToList();

        forecast.Publish(reconciled, _opts.OddsMargin, raw);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(ForecastMapper.ToDto(forecast, includeOdds: true));
    }
}
