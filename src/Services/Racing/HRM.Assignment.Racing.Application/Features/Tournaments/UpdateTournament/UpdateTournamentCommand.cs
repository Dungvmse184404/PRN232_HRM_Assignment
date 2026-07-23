using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.UpdateTournament;

public sealed record UpdateTournamentCommand(
    Guid TournamentId,
    string Name,
    string? Description,
    string? Location,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal? TotalPrizePool,
    int? MaxSlots) : ICommand<TournamentDto>;
