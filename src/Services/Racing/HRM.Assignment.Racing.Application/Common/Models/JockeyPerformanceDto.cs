namespace HRM.Assignment.Racing.Application.Common.Models;

/// <summary>Jockey's own performance stats, computed from Published results only (FR-32).</summary>
public sealed record JockeyPerformanceDto(
    Guid JockeyId,
    int TotalRaces,
    int Wins,
    int Top3Count,
    int TotalPoints,
    double AverageRank,
    double WinRate,
    decimal TotalPrize,
    IReadOnlyList<HorseResultRowDto> RecentResults,
    int? TournamentRank);
