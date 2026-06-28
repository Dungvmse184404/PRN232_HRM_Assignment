using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record JockeyInvitationDto(
    Guid Id,
    Guid RaceId,
    string RaceName,
    Guid HorseId,
    Guid OwnerUserId,
    Guid JockeyId,
    string JockeyFullName,
    short Status,
    string StatusName,
    string? Message,
    bool IsActive,
    DateTime InvitedAtUtc,
    DateTime? RespondedAtUtc)
{
    public static JockeyInvitationDto From(JockeyInvitation inv, string raceName, string jockeyFullName) => new(
        inv.Id, inv.RaceId, raceName, inv.HorseId, inv.OwnerUserId, inv.JockeyId,
        jockeyFullName, (short)inv.Status, inv.Status.ToString(),
        inv.Message, inv.IsActive, inv.InvitedAtUtc, inv.RespondedAtUtc);
}
