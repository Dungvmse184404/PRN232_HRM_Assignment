using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Racing.Domain.Results;

/// <summary>
/// Thứ tự về đích + điểm của 1 lượt đăng ký trong 1 vòng đua cụ thể (không phải cả cuộc đua).
/// Điểm các vòng của cùng 1 <see cref="RaceEntryId"/> trong cùng 1 cuộc đua được cộng dồn để suy ra
/// <see cref="RaceResult.FinishPosition"/> (hạng của cuộc đua) — xem <c>RoundPoints</c> và
/// <c>RecordRoundResultsHandler</c>.
/// </summary>
public sealed class RaceRoundResult : AggregateRoot<Guid>
{
    public Guid RoundId { get; private set; }
    public Guid RaceEntryId { get; private set; }
    public Guid HorseId { get; private set; }
    public Guid? JockeyId { get; private set; }
    public int FinishPosition { get; private set; }
    public int Points { get; private set; }
    public DateTime RecordedAtUtc { get; private set; }

    private RaceRoundResult() { }

    private RaceRoundResult(
        Guid id, Guid roundId, Guid raceEntryId, Guid horseId, Guid? jockeyId, int finishPosition, int points) : base(id)
    {
        RoundId = roundId;
        RaceEntryId = raceEntryId;
        HorseId = horseId;
        JockeyId = jockeyId;
        FinishPosition = finishPosition;
        Points = points;
        RecordedAtUtc = DateTime.UtcNow;
    }

    public static RaceRoundResult Create(
        Guid roundId, Guid raceEntryId, Guid horseId, Guid? jockeyId, int finishPosition, int points) =>
        new(Guid.NewGuid(), roundId, raceEntryId, horseId, jockeyId, finishPosition, points);

    /// <summary>Cho phép referee/admin sửa lại kết quả 1 vòng (trước khi cuộc đua được công bố chính thức).</summary>
    public void UpdateFinish(int finishPosition, int points)
    {
        FinishPosition = finishPosition;
        Points = points;
        RecordedAtUtc = DateTime.UtcNow;
    }
}
