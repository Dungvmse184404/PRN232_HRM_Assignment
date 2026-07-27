using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record JockeyDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string? LicenseNo,
    int? ExperienceYears,
    decimal? WeightKg,
    short Status,
    string StatusName,
    int TotalRaces,
    int TotalWins,
    DateTime CreatedAtUtc,
    string? Email,
    string? Phone)
{
    public static JockeyDto FromJockey(
        Jockey j,
        string? email = null,
        string? fullName = null) => new(
        j.Id, j.UserId, fullName ?? j.FullName, j.LicenseNo,
        j.ExperienceYears, j.WeightKg,
        (short)j.Status, j.Status.ToString(),
        j.TotalRaces, j.TotalWins, j.CreatedAtUtc,
        email, null);
}
