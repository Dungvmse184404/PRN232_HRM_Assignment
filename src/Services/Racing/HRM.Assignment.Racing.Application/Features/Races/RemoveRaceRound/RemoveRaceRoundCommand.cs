using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Races.RemoveRaceRound;

/// <summary>Admin xóa 1 vòng đua khỏi cuộc đua (FR-10).</summary>
public sealed record RemoveRaceRoundCommand(Guid RaceId, Guid RoundId) : ICommand<RaceDto>;
