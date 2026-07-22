using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Races.DeleteRace;

/// <summary>Admin soft-deletes a Scheduled race with no entries (FR-09/10 quản lý).</summary>
public sealed record DeleteRaceCommand(Guid RaceId) : ICommand;
