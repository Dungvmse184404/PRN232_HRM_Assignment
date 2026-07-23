using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Results.RecordRoundResults;

/// <summary>
/// Ghi nhận/sửa thứ tự về đích của một VÒNG đua cụ thể (không phải cả cuộc đua).
/// Điểm mỗi vòng theo <see cref="HRM.Assignment.Racing.Domain.Results.RoundPoints"/> (100/50/25/15/10/0),
/// sau đó cộng dồn điểm các vòng để tự suy ra hạng (FinishPosition) của cả cuộc đua (race-level RaceResult).
/// Referee được phân công và Admin đều được gọi (khác RecordRaceResultsCommand chỉ referee).
/// </summary>
public sealed record RecordRoundResultsCommand(
    Guid RaceId,
    Guid RoundId,
    IReadOnlyList<RecordRoundResultItem> Results) : ICommand;

public sealed record RecordRoundResultItem(
    Guid RaceEntryId,
    int FinishPosition);
