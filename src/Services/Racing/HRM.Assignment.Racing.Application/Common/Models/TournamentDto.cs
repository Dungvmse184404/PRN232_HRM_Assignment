using HRM.Assignment.Racing.Domain.Tournaments;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record TournamentDto(
    Guid Id,
    string Name,
    string? Description,
    string? Location,
    DateOnly StartDate,
    DateOnly EndDate,
    short Status,
    string StatusName,
    decimal? TotalPrizePool,
    int? MaxSlots,
    Guid CreatedBy,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    public static TournamentDto FromTournament(Tournament t) => new(
        t.Id,
        t.Name,
        t.Description,
        t.Location,
        t.StartDate,
        t.EndDate,
        (short)t.Status,
        t.Status.ToString(),
        t.TotalPrizePool,
        t.MaxSlots,
        t.CreatedBy,
        t.CreatedAtUtc,
        t.UpdatedAtUtc);
}
