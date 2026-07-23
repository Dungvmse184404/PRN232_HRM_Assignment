using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.CreateTournament;

public sealed record CreateTournamentCommand(
    string Name,
    string? Description,
    string? Location,
    DateOnly StartDate,
    DateOnly EndDate,
    int? MaxSlots) : ICommand<TournamentDto>;
