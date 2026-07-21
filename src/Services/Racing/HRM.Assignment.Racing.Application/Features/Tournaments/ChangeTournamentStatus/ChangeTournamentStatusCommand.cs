using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.ChangeTournamentStatus;

public sealed record ChangeTournamentStatusCommand(Guid TournamentId, TournamentStatus Status) : ICommand;
