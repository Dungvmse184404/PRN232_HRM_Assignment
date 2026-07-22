using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races.Events;

namespace HRM.Assignment.Racing.Domain.Races;

/// <summary>A single race within a tournament, run on a track (FR-10/12).</summary>
public sealed class Race : AggregateRoot<Guid>, ISoftDeletable
{
    private readonly List<RaceRound> _rounds = new();

    public Guid TournamentId { get; private set; }
    public Guid TrackId { get; private set; }
    public string Name { get; private set; } = default!;
    public DateTime ScheduledStart { get; private set; }
    public DateTime? ScheduledEnd { get; private set; }
    public int DistanceM { get; private set; }
    public int MaxHorses { get; private set; }
    public DateTime? RegistrationDeadline { get; private set; }
    public RaceStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public bool IsActive { get; private set; } = true;

    public IReadOnlyCollection<RaceRound> Rounds => _rounds.AsReadOnly();

    private Race() { }

    private Race(Guid id, Guid tournamentId, Guid trackId, string name, DateTime scheduledStart,
        DateTime? scheduledEnd, int distanceM, int maxHorses, DateTime? registrationDeadline) : base(id)
    {
        TournamentId = tournamentId;
        TrackId = trackId;
        Name = name;
        ScheduledStart = scheduledStart;
        ScheduledEnd = scheduledEnd;
        DistanceM = distanceM;
        MaxHorses = maxHorses;
        RegistrationDeadline = registrationDeadline;
        Status = RaceStatus.Scheduled;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static Race Create(Guid tournamentId, Guid trackId, string name, DateTime scheduledStart,
        DateTime? scheduledEnd, int distanceM, int maxHorses, DateTime? registrationDeadline) =>
        new(Guid.NewGuid(), tournamentId, trackId, name, scheduledStart, scheduledEnd, distanceM, maxHorses, registrationDeadline);

    public void UpdateDetails(string name, DateTime scheduledStart, DateTime? scheduledEnd,
        int distanceM, int maxHorses, DateTime? registrationDeadline)
    {
        Name = name;
        ScheduledStart = scheduledStart;
        ScheduledEnd = scheduledEnd;
        DistanceM = distanceM;
        MaxHorses = maxHorses;
        RegistrationDeadline = registrationDeadline;
    }

    public void AddRound(RaceRound round) => _rounds.Add(round);

    /// <summary>Remove a round from the race (FR-10 cập nhật vòng đua).</summary>
    public void RemoveRound(RaceRound round) => _rounds.Remove(round);

    /// <summary>
    /// C2 fix: enforce race lifecycle state machine.
    /// Scheduled → RegistrationOpen | Cancelled; RegistrationOpen → RegistrationClosed | Cancelled;
    /// RegistrationClosed → Ongoing; Ongoing → Finished. Finished/Cancelled là terminal.
    /// </summary>
    public void ChangeStatus(RaceStatus next)
    {
        if (!CanTransitionTo(next))
            throw new InvalidOperationException(
                $"Không thể chuyển trạng thái cuộc đua từ '{Status}' sang '{next}'.");
        Status = next;
    }

    public bool CanTransitionTo(RaceStatus next) => Status switch
    {
        RaceStatus.Scheduled => next is RaceStatus.RegistrationOpen or RaceStatus.Cancelled,
        RaceStatus.RegistrationOpen => next is RaceStatus.RegistrationClosed or RaceStatus.Cancelled,
        RaceStatus.RegistrationClosed => next is RaceStatus.Ongoing,
        RaceStatus.Ongoing => next is RaceStatus.Finished,
        _ => false
    };

    public void OpenRegistration() => Status = RaceStatus.RegistrationOpen;

    /// <summary>Soft-delete (FR-09/10 quản lý). Chỉ cho phép khi chưa bắt đầu.</summary>
    public void Deactivate() => IsActive = false;

    /// <summary>
    /// Records that this race's results have been published (FR-29). Race itself has
    /// no "Published" status — publication state lives on <c>RaceResult.Status</c>;
    /// this only raises the integration event for the Prediction service.
    /// </summary>
    public void RaiseResultsPublished(Guid winnerHorseId) =>
        RaiseDomainEvent(new RaceResultPublishedDomainEvent(Id, winnerHorseId));
}
