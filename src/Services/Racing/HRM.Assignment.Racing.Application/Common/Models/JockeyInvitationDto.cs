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
    DateTime? RespondedAtUtc,
    DateTime RaceScheduledStart = default,
    // Enriched via gRPC (Horse.HorseLookup) - chỉ vài handler cần tên ngựa (vd GetMyAssignedRaces)
    // mới truyền vào; các handler khác để mặc định null, không ảnh hưởng (xem ADR-0006).
    string? HorseName = null,
    // Để FE nhóm "Cuộc đua của tôi"/"Lời mời điều khiển ngựa" theo mùa giải (tournament).
    Guid TournamentId = default,
    string TournamentName = "")
{
    public static JockeyInvitationDto From(
        JockeyInvitation inv, string raceName, string jockeyFullName, DateTime raceScheduledStart = default,
        Guid tournamentId = default, string tournamentName = "") => new(
        inv.Id, inv.RaceId, raceName, inv.HorseId, inv.OwnerUserId, inv.JockeyId,
        jockeyFullName, (short)inv.Status, inv.Status.ToString(),
        inv.Message, inv.IsActive, inv.InvitedAtUtc, inv.RespondedAtUtc, raceScheduledStart,
        TournamentId: tournamentId, TournamentName: tournamentName);
}
