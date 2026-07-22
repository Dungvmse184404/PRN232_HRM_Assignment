using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Races.UpdateRaceRound;

/// <summary>Admin sửa thông tin 1 vòng đua đã tồn tại (FR-10).</summary>
public sealed record UpdateRaceRoundCommand(
    Guid RaceId,
    Guid RoundId,
    int RoundNumber,
    string? Name,
    DateTime? ScheduledTime) : ICommand<RaceDto>;
