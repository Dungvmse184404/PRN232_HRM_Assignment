using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Races.CreateRace;

public sealed record CreateRaceCommand(
    Guid TournamentId,
    Guid TrackId,
    string Name,
    DateTime ScheduledStart,
    DateTime? ScheduledEnd,
    int DistanceM,
    int MaxHorses,
    DateTime? RegistrationDeadline,
    IReadOnlyList<CreateRaceRoundItem> Rounds) : ICommand<RaceDto>;

public sealed record CreateRaceRoundItem(int RoundNumber, string? Name, DateTime? ScheduledTime);
