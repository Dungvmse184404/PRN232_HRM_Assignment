using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Application.Features.Results.PublishRaceResults;

namespace HRM.Assignment.Racing.API.Contracts;

// ---- Tournament ----
public sealed record CreateTournamentRequest(
    string Name,
    string? Description,
    string? Location,
    DateOnly StartDate,
    DateOnly EndDate,
    int? MaxSlots);

public sealed record UpdateTournamentRequest(
    string Name,
    string? Description,
    string? Location,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal? TotalPrizePool,
    int? MaxSlots);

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

// ---- Race Round ----
public sealed record AddRaceRoundRequest(int RoundNumber, string? Name, DateTime? ScheduledTime);

public sealed record UpdateRaceRoundRequest(int RoundNumber, string? Name, DateTime? ScheduledTime);

// ---- Race Entry ----
public sealed record RegisterHorseRequest(Guid RaceId, Guid HorseId);

// ---- Track ----
public sealed record CreateTrackRequest(string Name, int LengthM, string? SurfaceType, string? Location);

public sealed record UpdateTrackRequest(string Name, int LengthM, string? SurfaceType, string? Location);

// ---- Race Status ----
public sealed record ChangeRaceStatusRequest(RaceStatus Status);

// ---- Tournament Status ----
public sealed record ChangeStatusRequest(TournamentStatus Status);

// ---- Jockey & Lời mời điều khiển (FR-16, FR-19, FR-22) ----
public sealed record SendInvitationRequest(
    Guid RaceId,
    Guid HorseId,
    Guid JockeyUserId,
    string? Message);

public sealed record RespondToInvitationRequest(
    InvitationStatus Response);

public sealed record UpdateJockeyStatusRequest(
    JockeyStatus Status);

public sealed record UpdateJockeyProfileRequest(
    string? LicenseNo,
    int? ExperienceYears,
    decimal? WeightKg);

// ---- Results (FR-29) ----
public sealed record PublishRaceResultsRequest(
    string? Note,
    List<PublishPrizeItem> Prizes);
