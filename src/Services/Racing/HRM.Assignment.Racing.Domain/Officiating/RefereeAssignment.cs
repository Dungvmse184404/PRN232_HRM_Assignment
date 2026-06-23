using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Officiating;

/// <summary>Assigns a referee (Identity user) to a race (FR-23).</summary>
public sealed class RefereeAssignment : AggregateRoot<Guid>
{
    public Guid RaceId { get; private set; }
    public Guid RefereeUserId { get; private set; }
    public Guid AssignedBy { get; private set; }
    public AssignmentStatus Status { get; private set; }
    public DateTime AssignedAtUtc { get; private set; }

    private RefereeAssignment() { }

    private RefereeAssignment(Guid id, Guid raceId, Guid refereeUserId, Guid assignedBy) : base(id)
    {
        RaceId = raceId;
        RefereeUserId = refereeUserId;
        AssignedBy = assignedBy;
        Status = AssignmentStatus.Assigned;
        AssignedAtUtc = DateTime.UtcNow;
    }

    public static RefereeAssignment Create(Guid raceId, Guid refereeUserId, Guid assignedBy) =>
        new(Guid.NewGuid(), raceId, refereeUserId, assignedBy);

    public void ChangeStatus(AssignmentStatus status) => Status = status;
}
