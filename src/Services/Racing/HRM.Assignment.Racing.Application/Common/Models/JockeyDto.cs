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
    DateTime CreatedAtUtc)
{
    public static JockeyDto FromJockey(Jockey j) => new(
        j.Id, j.UserId, j.FullName, j.LicenseNo,
        j.ExperienceYears, j.WeightKg,
        (short)j.Status, j.Status.ToString(),
        j.TotalRaces, j.TotalWins, j.CreatedAtUtc);
}
