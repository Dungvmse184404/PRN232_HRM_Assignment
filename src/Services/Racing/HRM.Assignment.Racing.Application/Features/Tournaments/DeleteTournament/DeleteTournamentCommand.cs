using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.DeleteTournament;

/// <summary>Admin soft-deletes a Draft tournament (FR-09 quản lý).</summary>
public sealed record DeleteTournamentCommand(Guid TournamentId) : ICommand;
