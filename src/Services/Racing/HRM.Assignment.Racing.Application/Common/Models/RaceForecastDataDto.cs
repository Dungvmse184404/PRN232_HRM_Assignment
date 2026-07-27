namespace HRM.Assignment.Racing.Application.Common.Models;

/// <summary>
/// Everything the Prediction service needs to feed the AI win-probability forecast for one race,
/// gathered in a single read. Season stats are scoped to the race's own tournament and computed
/// from Published results only. Served over gRPC (RaceForecastData) - see ADR-0006.
/// </summary>
public sealed record RaceForecastDataDto(
    Guid RaceId,
    string RaceName,
    string TrackName,
    int DistanceM,
    DateTime ScheduledStartUtc,
    IReadOnlyList<HorseForecastInputDto> Horses);

/// <summary>One horse in the field with its season history and jockey form.
/// <paramref name="HorseName"/> is best-effort (enriched via Horse gRPC) - may be null.</summary>
public sealed record HorseForecastInputDto(
    Guid HorseId,
    string? HorseName,
    Guid? JockeyId,
    string? JockeyName,
    int? LaneNo,
    int SeasonRaces,
    int SeasonWins,
    int SeasonTop3,
    int SeasonPoints,
    double JockeyWinRate,
    double JockeyAvgRank);
