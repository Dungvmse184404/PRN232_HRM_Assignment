using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Races.AddRaceRound;

/// <summary>Admin thêm 1 vòng đua vào cuộc đua đã tồn tại (FR-10).</summary>
public sealed record AddRaceRoundCommand(
    Guid RaceId,
    int RoundNumber,
    string? Name,
    DateTime? ScheduledTime) : ICommand<RaceDto>;
