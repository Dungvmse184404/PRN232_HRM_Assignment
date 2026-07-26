namespace HRM.Assignment.Racing.Application.Common.Models;

/// <summary>Race results view for FR-30 - <c>GET races/{raceId}/results</c>.</summary>
public sealed record RaceResultsSummaryDto(
    Guid RaceId,
    Guid TournamentId,
    short ResultStatus,
    string ResultStatusName,
    bool IsOfficial,
    DateTime? PublishedAtUtc,
    IReadOnlyList<RaceResultRowDto> Results);

public sealed record RaceResultRowDto(
    int? Rank,
    Guid HorseId,
    Guid? JockeyId,
    int? FinishTimeMs,
    int Points,
    decimal PrizeAmount,
    // Enriched via gRPC (Identity.UserLookup) in the handler - null if not resolved (ADR-0006).
    string? JockeyName = null);
