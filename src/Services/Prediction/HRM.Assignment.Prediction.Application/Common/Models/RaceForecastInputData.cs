namespace HRM.Assignment.Prediction.Application.Common.Models;

/// <summary>
/// The race field + per-horse history pulled from Racing (gRPC RaceForecastData) that gets fed to
/// the AI. Provider-neutral: mirrors the proto but stays inside the Application layer.
/// </summary>
public sealed record RaceForecastInputData(
    Guid RaceId,
    string RaceName,
    string TrackName,
    int DistanceM,
    DateTime ScheduledStartUtc,
    IReadOnlyList<HorseForecastInput> Horses);

public sealed record HorseForecastInput(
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
