using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Results;

/// <summary>
/// An entry's finishing result (FR-27/29/30). RaceId/RaceEntryId/JockeyId are
/// local FKs; HorseId/ConfirmedBy are cross-service refs.
/// </summary>
public sealed class RaceResult : AggregateRoot<Guid>, ISoftDeletable
{
    public Guid RaceId { get; private set; }
    public Guid RaceEntryId { get; private set; }
    public Guid HorseId { get; private set; }
    public Guid? JockeyId { get; private set; }
    public int? FinishPosition { get; private set; }
    public int? FinishTimeMs { get; private set; }
    public ResultStatus Status { get; private set; }
    public bool IsActive { get; private set; }
    public Guid? ConfirmedBy { get; private set; }
    public DateTime? ConfirmedAtUtc { get; private set; }
    public DateTime? PublishedAtUtc { get; private set; }

    private RaceResult() { }

    private RaceResult(Guid id, Guid raceId, Guid raceEntryId, Guid horseId, Guid? jockeyId) : base(id)
    {
        RaceId = raceId;
        RaceEntryId = raceEntryId;
        HorseId = horseId;
        JockeyId = jockeyId;
        Status = ResultStatus.Pending;
        IsActive = true;
    }

    public static RaceResult Create(Guid raceId, Guid raceEntryId, Guid horseId, Guid? jockeyId) =>
        new(Guid.NewGuid(), raceId, raceEntryId, horseId, jockeyId);

    public void RecordFinish(int? position, int? timeMs) { FinishPosition = position; FinishTimeMs = timeMs; }

    public void Confirm(Guid refereeUserId)
    {
        Status = ResultStatus.RefereeConfirmed;
        ConfirmedBy = refereeUserId;
        ConfirmedAtUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Đưa kết quả về lại Pending khi dữ liệu vòng đua bên dưới bị sửa sau khi đã Confirm —
    /// buộc referee xác nhận lại trước khi có thể công bố (FR-27). Không tác động nếu đã Published.
    /// </summary>
    public void ResetToPending()
    {
        if (Status != ResultStatus.RefereeConfirmed) return;
        Status = ResultStatus.Pending;
        ConfirmedBy = null;
        ConfirmedAtUtc = null;
    }

    public void Publish() { Status = ResultStatus.Published; PublishedAtUtc = DateTime.UtcNow; }

    /// <summary>Soft-delete when the underlying horse is deleted (HorseDeleted cascade).</summary>
    public void Deactivate() => IsActive = false;
}
