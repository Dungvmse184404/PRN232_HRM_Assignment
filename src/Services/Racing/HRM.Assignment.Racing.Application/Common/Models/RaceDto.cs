using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record RaceDto(
    Guid Id,
    Guid TournamentId,
    string TournamentName,
    Guid TrackId,
    string TrackName,
    string Name,
    DateTime ScheduledStart,
    DateTime? ScheduledEnd,
    int DistanceM,
    int MaxHorses,
    int EntryCount,
    DateTime? RegistrationDeadline,
    short Status,
    string StatusName,
    DateTime CreatedAtUtc,
    IReadOnlyList<RaceRoundDto> Rounds);

public sealed record RaceRoundDto(
    Guid Id,
    Guid RaceId,
    int RoundNumber,
    string? Name,
    DateTime? ScheduledTime,
    short Status,
    string StatusName)
{
    public static RaceRoundDto FromRound(RaceRound r) => new(
        r.Id, r.RaceId, r.RoundNumber, r.Name, r.ScheduledTime,
        (short)r.Status, r.Status.ToString());
}
