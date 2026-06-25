using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;

namespace HRM.Assignment.Racing.API.Contracts;

// ---- Tournament ----
public sealed record CreateTournamentRequest(
    string Name,
    string? Description,
    string? Location,
    DateOnly StartDate,
    DateOnly EndDate);

public sealed record UpdateTournamentRequest(
    string Name,
    string? Description,
    string? Location,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal? TotalPrizePool);

// ---- Race ----
public sealed record CreateRaceRequest(
    Guid TournamentId,
    Guid TrackId,
    string Name,
    DateTime ScheduledStart,
    DateTime? ScheduledEnd,
    int DistanceM,
    int MaxHorses,
    DateTime? RegistrationDeadline,
    List<CreateRaceRoundItem> Rounds);

public sealed record UpdateRaceRequest(
    string Name,
    DateTime ScheduledStart,
    DateTime? ScheduledEnd,
    int DistanceM,
    int MaxHorses,
    DateTime? RegistrationDeadline);

// ---- Race Entry ----
public sealed record RegisterHorseRequest(Guid RaceId, Guid HorseId);
