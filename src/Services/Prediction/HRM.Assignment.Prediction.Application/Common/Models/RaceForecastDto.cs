namespace HRM.Assignment.Prediction.Application.Common.Models;

/// <summary>API view of a stored AI win-probability forecast for a race.</summary>
public sealed record RaceForecastDto(
    Guid Id,
    Guid RaceId,
    string Model,
    string PromptVersion,
    short Status,
    string StatusName,
    DateTime GeneratedAtUtc,
    DateTime ExpiresAtUtc,
    IReadOnlyList<RaceForecastHorseDto> Horses);

public sealed record RaceForecastHorseDto(
    Guid HorseId,
    decimal WinProbability,
    string? Reasoning,
    // Tỉ lệ cược gợi ý - CHỈ trả về cho Admin. Với role khác luôn null (AI forecast tách khỏi betting).
    decimal? SuggestedOdds);
