using HRM.Assignment.Prediction.Application.Common.Models;
using HRM.Assignment.Prediction.Domain.Forecasts;

namespace HRM.Assignment.Prediction.Application.Features.Forecasts;

internal static class ForecastMapper
{
    /// <param name="includeOdds">Chỉ true khi caller là Admin - suggested odds bị ẩn với role khác.</param>
    public static RaceForecastDto ToDto(RaceForecast f, bool includeOdds) => new(
        f.Id,
        f.RaceId,
        f.Model,
        f.PromptVersion,
        (short)f.Status,
        f.Status.ToString(),
        f.GeneratedAtUtc,
        f.ExpiresAtUtc,
        f.Horses
            .OrderByDescending(h => h.WinProbability)
            .Select(h => new RaceForecastHorseDto(
                h.HorseId, h.WinProbability, h.Reasoning,
                includeOdds ? h.SuggestedOdds : null))
            .ToList());
}
