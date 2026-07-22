using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;

namespace HRM.Assignment.Racing.Application.Features.Races.UpdateRace;

public sealed record UpdateRaceCommand(
    Guid RaceId,
    string Name,
    DateTime ScheduledStart,
    DateTime? ScheduledEnd,
    int DistanceM,
    int MaxHorses,
    DateTime? RegistrationDeadline,
    IReadOnlyList<CreateRaceRoundItem> Rounds) : ICommand;
