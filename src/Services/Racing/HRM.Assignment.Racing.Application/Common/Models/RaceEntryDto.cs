using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record RaceEntryDto(
    Guid Id,
    Guid RaceId,
    string RaceName,
    Guid HorseId,
    Guid OwnerUserId,
    Guid? JockeyId,
    int? LaneNo,
    short Status,
    string StatusName,
    bool IsActive,
    DateTime RegisteredAtUtc,
    DateTime? ConfirmedAtUtc,
    // Enriched via gRPC (Horse.HorseLookup / Identity.UserLookup) after the base read - null
    // if not resolved (service unreachable, or the id no longer exists there). See ADR-0006.
    string? HorseName = null,
    string? OwnerEmail = null,
    string? OwnerFullName = null,
    string? JockeyName = null)
{
    public static RaceEntryDto FromEntry(RaceEntry e, string raceName) => new(
        e.Id, e.RaceId, raceName, e.HorseId, e.OwnerUserId,
        e.JockeyId, e.LaneNo, (short)e.Status, e.Status.ToString(),
        e.IsActive, e.RegisteredAtUtc, e.ConfirmedAtUtc);
}
