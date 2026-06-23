using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Entries;

/// <summary>
/// A horse registered for a race (FR-13/15/20). HorseId/OwnerUserId are
/// cross-service refs (Horse/Identity); JockeyId is a local FK to jockeys.
/// </summary>
public sealed class RaceEntry : AggregateRoot<Guid>, ISoftDeletable
{
    public Guid RaceId { get; private set; }
    public Guid HorseId { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public Guid? JockeyId { get; private set; }
    public int? LaneNo { get; private set; }
    public EntryStatus Status { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime RegisteredAtUtc { get; private set; }
    public DateTime? ConfirmedAtUtc { get; private set; }

    private RaceEntry() { }

    private RaceEntry(Guid id, Guid raceId, Guid horseId, Guid ownerUserId) : base(id)
    {
        RaceId = raceId;
        HorseId = horseId;
        OwnerUserId = ownerUserId;
        Status = EntryStatus.Registered;
        IsActive = true;
        RegisteredAtUtc = DateTime.UtcNow;
    }

    public static RaceEntry Register(Guid raceId, Guid horseId, Guid ownerUserId) =>
        new(Guid.NewGuid(), raceId, horseId, ownerUserId);

    public void ChangeStatus(EntryStatus status) => Status = status;
    public void AssignJockey(Guid jockeyId) => JockeyId = jockeyId;
    public void AssignLane(int laneNo) => LaneNo = laneNo;
    public void Confirm() { Status = EntryStatus.Confirmed; ConfirmedAtUtc = DateTime.UtcNow; }

    /// <summary>Soft-delete when the underlying horse is deleted (HorseDeleted cascade).</summary>
    public void Deactivate() => IsActive = false;
}
