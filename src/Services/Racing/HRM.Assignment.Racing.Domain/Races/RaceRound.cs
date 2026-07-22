using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Races;

/// <summary>A round/heat of a race (FR-10). Belongs to a <see cref="Race"/> (local FK).</summary>
public sealed class RaceRound : AggregateRoot<Guid>
{
    public Guid RaceId { get; private set; }
    public int RoundNumber { get; private set; }
    public string? Name { get; private set; }
    public DateTime? ScheduledTime { get; private set; }
    public RoundStatus Status { get; private set; }

    private RaceRound() { }

    public RaceRound(Guid id, Guid raceId, int roundNumber, string? name, DateTime? scheduledTime) : base(id)
    {
        RaceId = raceId;
        RoundNumber = roundNumber;
        Name = name;
        ScheduledTime = scheduledTime;
        Status = RoundStatus.Pending;
    }

    public void ChangeStatus(RoundStatus status) => Status = status;

    /// <summary>Update editable fields of a round (FR-10 cập nhật vòng đua).</summary>
    public void UpdateDetails(string? name, DateTime? scheduledTime)
    {
        Name = name;
        ScheduledTime = scheduledTime;
    }
}
