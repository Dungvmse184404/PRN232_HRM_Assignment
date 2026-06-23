using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Officiating;

/// <summary>A referee's pre-race eligibility check of an entry (FR-24). RaceEntryId is a local FK.</summary>
public sealed class HorseInspection : AggregateRoot<Guid>
{
    public Guid RaceEntryId { get; private set; }
    public Guid RefereeUserId { get; private set; }
    public InspectionResult Result { get; private set; }
    public string? Note { get; private set; }
    public DateTime InspectedAtUtc { get; private set; }

    private HorseInspection() { }

    private HorseInspection(Guid id, Guid raceEntryId, Guid refereeUserId, InspectionResult result, string? note) : base(id)
    {
        RaceEntryId = raceEntryId;
        RefereeUserId = refereeUserId;
        Result = result;
        Note = note;
        InspectedAtUtc = DateTime.UtcNow;
    }

    public static HorseInspection Create(Guid raceEntryId, Guid refereeUserId, InspectionResult result, string? note) =>
        new(Guid.NewGuid(), raceEntryId, refereeUserId, result, note);
}
