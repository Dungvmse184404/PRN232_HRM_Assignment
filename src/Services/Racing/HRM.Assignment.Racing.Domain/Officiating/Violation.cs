using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Officiating;

/// <summary>A violation recorded by a referee during a race (FR-26). Entry/Jockey are optional local FKs.</summary>
public sealed class Violation : AggregateRoot<Guid>
{
    public Guid RaceId { get; private set; }
    public Guid? RaceEntryId { get; private set; }
    public Guid? JockeyId { get; private set; }
    public string Type { get; private set; } = default!;
    public ViolationSeverity Severity { get; private set; }
    public string? Penalty { get; private set; }
    public string? Note { get; private set; }
    public Guid RecordedBy { get; private set; }
    public DateTime RecordedAtUtc { get; private set; }

    private Violation() { }

    private Violation(Guid id, Guid raceId, Guid? raceEntryId, Guid? jockeyId, string type,
        ViolationSeverity severity, string? penalty, string? note, Guid recordedBy) : base(id)
    {
        RaceId = raceId;
        RaceEntryId = raceEntryId;
        JockeyId = jockeyId;
        Type = type;
        Severity = severity;
        Penalty = penalty;
        Note = note;
        RecordedBy = recordedBy;
        RecordedAtUtc = DateTime.UtcNow;
    }

    public static Violation Record(Guid raceId, Guid? raceEntryId, Guid? jockeyId, string type,
        ViolationSeverity severity, string? penalty, string? note, Guid recordedBy) =>
        new(Guid.NewGuid(), raceId, raceEntryId, jockeyId, type, severity, penalty, note, recordedBy);
}
