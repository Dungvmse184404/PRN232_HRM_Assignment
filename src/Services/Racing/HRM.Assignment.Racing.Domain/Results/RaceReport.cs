using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Racing.Domain.Results;

/// <summary>A referee's match report for a race (FR-28).</summary>
public sealed class RaceReport : AggregateRoot<Guid>
{
    public Guid RaceId { get; private set; }
    public Guid RefereeUserId { get; private set; }
    public string? Summary { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private RaceReport() { }

    private RaceReport(Guid id, Guid raceId, Guid refereeUserId, string? summary) : base(id)
    {
        RaceId = raceId;
        RefereeUserId = refereeUserId;
        Summary = summary;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static RaceReport Create(Guid raceId, Guid refereeUserId, string? summary) =>
        new(Guid.NewGuid(), raceId, refereeUserId, summary);
}
