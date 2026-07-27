using HRM.Assignment.Prediction.Application.Common.Messaging;
using HRM.Assignment.Prediction.Application.Common.Models;

namespace HRM.Assignment.Prediction.Application.Features.Forecasts.GenerateRaceForecast;

/// <summary>
/// Admin generates (or regenerates) the AI win-probability forecast for a race. Reuses a cached,
/// non-expired forecast unless <paramref name="ForceRegenerate"/> is set.
/// </summary>
public sealed record GenerateRaceForecastCommand(Guid RaceId, bool ForceRegenerate = false)
    : ICommand<RaceForecastDto>;
