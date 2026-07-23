using System.Collections.Generic;

namespace HRM.Assignment.Racing.Application.Common.Models;

/// <summary>
/// Kết quả theo từng vòng đua của một cuộc đua, kèm bảng tổng điểm/hạng cộng dồn (FR round-results).
/// </summary>
public sealed record RaceRoundResultsDto(
    Guid RaceId,
    IReadOnlyList<RoundResultGroupDto> Rounds,
    IReadOnlyList<RaceEntryTotalDto> Totals);

/// <summary>Kết quả của một vòng đua cụ thể - thứ tự về đích + điểm (100/50/25/15/10/0) từng ngựa.</summary>
public sealed record RoundResultGroupDto(
    Guid RoundId,
    int RoundNumber,
    string? Name,
    IReadOnlyList<RaceRoundResultRowDto> Rows);

public sealed record RaceRoundResultRowDto(
    Guid RaceEntryId,
    Guid HorseId,
    Guid? JockeyId,
    int FinishPosition,
    int Points);

/// <summary>Tổng điểm các vòng của một ngựa trong cuộc đua, cùng hạng cuộc đua tự suy ra từ tổng điểm đó.</summary>
public sealed record RaceEntryTotalDto(
    Guid RaceEntryId,
    Guid HorseId,
    Guid? JockeyId,
    int TotalPoints,
    int? RaceFinishPosition);
