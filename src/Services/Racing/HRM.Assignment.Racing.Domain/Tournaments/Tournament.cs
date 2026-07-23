using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Tournaments;

/// <summary>A tournament that groups races (FR-09). Created by an Admin (cross-service ref to Identity).</summary>
public sealed class Tournament : AuditableAggregateRoot<Guid>
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? Location { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public TournamentStatus Status { get; private set; }
    public decimal? TotalPrizePool { get; private set; }
    public int? MaxSlots { get; private set; }
    public Guid CreatedBy { get; private set; }

    private Tournament() { }

    private Tournament(Guid id, string name, string? description, string? location,
        DateOnly startDate, DateOnly endDate, int? maxSlots, Guid createdBy) : base(id)
    {
        Name = name;
        Description = description;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;
        Status = TournamentStatus.Draft;
        MaxSlots = maxSlots;
        CreatedBy = createdBy;
    }

    public static Tournament Create(string name, string? description, string? location,
        DateOnly startDate, DateOnly endDate, int? maxSlots, Guid createdBy) =>
        new(Guid.NewGuid(), name, description, location, startDate, endDate, maxSlots, createdBy);

    public void UpdateDetails(string name, string? description, string? location,
        DateOnly startDate, DateOnly endDate, int? maxSlots)
    {
        Name = name;
        Description = description;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;
        MaxSlots = maxSlots;
        MarkUpdated();
    }

    public void ChangeStatus(TournamentStatus status) { Status = status; MarkUpdated(); }
    public void SetPrizePool(decimal? amount) { TotalPrizePool = amount; MarkUpdated(); }
}
