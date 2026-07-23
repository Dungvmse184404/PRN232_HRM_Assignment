namespace HRM.Assignment.Racing.Application.Common.Models;

/// <summary>Minimal read-only polling view for FR-25 - <c>GET races/{raceId}/live-status</c>.</summary>
public sealed record RaceLiveStatusDto(
    Guid RaceId,
    short Status,
    string StatusName,
    DateTime ScheduledStart,
    DateTime? ScheduledEnd,
    DateTime LastActivityAtUtc,
    bool HasUnofficialResults,
    int ViolationCount,
    bool HasRaceReport);
