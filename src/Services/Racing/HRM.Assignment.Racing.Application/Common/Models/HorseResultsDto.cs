namespace HRM.Assignment.Racing.Application.Common.Models;

/// <summary>Horse Owner's view of their horse's published results (FR-31).</summary>
public sealed record HorseResultsDto(
    Guid HorseId,
    HorseResultsSummaryDto Summary,
    IReadOnlyList<HorseResultRowDto> Results,
    int PageNumber,
    int PageSize,
    int TotalCount,
    TournamentStandingRowDto? TournamentStanding);

public sealed record HorseResultsSummaryDto(
    int TotalRaces,
    int Wins,
    int Top3Count,
    int TotalPoints,
    decimal TotalPrize);

public sealed record HorseResultRowDto(
    Guid TournamentId,
    Guid RaceId,
    int? Rank,
    int? FinishTimeMs,
    int Points,
    decimal PrizeAmount,
    short ResultStatus,
    DateTime? PublishedAtUtc);
