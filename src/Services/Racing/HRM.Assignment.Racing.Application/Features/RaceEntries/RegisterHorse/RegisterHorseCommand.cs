using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.RegisterHorse;

public sealed record RegisterHorseCommand(
    Guid RaceId,
    Guid HorseId) : ICommand<RaceEntryDto>;
