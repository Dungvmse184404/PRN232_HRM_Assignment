using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Races.ChangeRaceStatus;

public sealed record ChangeRaceStatusCommand(Guid RaceId, RaceStatus Status) : ICommand;
