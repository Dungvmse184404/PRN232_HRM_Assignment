namespace HRM.Assignment.Racing.Application.Common.Models;

/// <summary>Leaderboard row for FR-30 - <c>GET tournaments/{tournamentId}/standings</c>.</summary>
public sealed record TournamentStandingRowDto(
    int Rank,
    Guid HorseId,
    int TotalPoints,
    int Wins,
    int Top3Count,
    decimal TotalPrize,
    DateTime? LastUpdatedAtUtc);
