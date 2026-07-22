using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Tournaments;

/// <summary>A tournament that groups races (FR-09). Created by an Admin (cross-service ref to Identity).</summary>
public sealed class Tournament : AuditableAggregateRoot<Guid>, ISoftDeletable
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? Location { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public TournamentStatus Status { get; private set; }
    public decimal? TotalPrizePool { get; private set; }
    public Guid CreatedBy { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Tournament() { }

    private Tournament(Guid id, string name, string? description, string? location,
        DateOnly startDate, DateOnly endDate, Guid createdBy) : base(id)
    {
        Name = name;
        Description = description;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;
        Status = TournamentStatus.Draft;
        CreatedBy = createdBy;
    }

    public static Tournament Create(string name, string? description, string? location,
        DateOnly startDate, DateOnly endDate, Guid createdBy) =>
        new(Guid.NewGuid(), name, description, location, startDate, endDate, createdBy);

    public void UpdateDetails(string name, string? description, string? location,
        DateOnly startDate, DateOnly endDate)
    {
        Name = name;
        Description = description;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;
        MarkUpdated();
    }

    /// <summary>
    /// C2 fix: enforce tournament lifecycle state machine.
    /// Draft → Published | Cancelled; Published → Ongoing | Cancelled; Ongoing → Finished.
    /// Finished/Cancelled là terminal (không chuyển được nữa).
    /// </summary>
    public void ChangeStatus(TournamentStatus next)
    {
        var allowed = Status switch
        {
            TournamentStatus.Draft => new[] { TournamentStatus.Published, TournamentStatus.Cancelled },
            TournamentStatus.Published => new[] { TournamentStatus.Ongoing, TournamentStatus.Cancelled },
            TournamentStatus.Ongoing => new[] { TournamentStatus.Finished },
            _ => Array.Empty<TournamentStatus>()
        };

        if (!allowed.Contains(next))
            throw new InvalidOperationException(
                $"Không thể chuyển trạng thái giải đấu từ '{Status}' sang '{next}'.");

        Status = next;
        MarkUpdated();
    }

    /// <summary>Non-throwing variant used by handlers that prefer Result&lt;T&gt; over exceptions.</summary>
    public bool CanTransitionTo(TournamentStatus next) => Status switch
    {
        TournamentStatus.Draft => next is TournamentStatus.Published or TournamentStatus.Cancelled,
        TournamentStatus.Published => next is TournamentStatus.Ongoing or TournamentStatus.Cancelled,
        TournamentStatus.Ongoing => next is TournamentStatus.Finished,
        _ => false
    };
    public void SetPrizePool(decimal? amount) { TotalPrizePool = amount; MarkUpdated(); }

    /// <summary>Soft-delete (FR-09 quản lý). Chỉ cho phép khi còn Draft.</summary>
    public void Deactivate() { IsActive = false; MarkUpdated(); }
}
