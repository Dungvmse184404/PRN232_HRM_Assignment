using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races.Events;

namespace HRM.Assignment.Racing.Domain.Races;

/// <summary>A single race within a tournament, run on a track (FR-10/12).</summary>
public sealed class Race : AggregateRoot<Guid>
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

    /// <summary>Removes a round by id. Returns false if no round with that id exists.</summary>
    public bool RemoveRound(Guid roundId) => _rounds.RemoveAll(r => r.Id == roundId) > 0;

    public void ChangeStatus(RaceStatus status) => Status = status;

    /// <summary>
    /// Marks every round of this race as Finished. Called when results are published so the
    /// monitor UI stops showing rounds stuck at "Chờ" (Pending) after the race is done.
    /// </summary>
    public void FinishAllRounds()
    {
        foreach (var round in _rounds)
            round.ChangeStatus(RoundStatus.Finished);
    }

    public void OpenRegistration() => Status = RaceStatus.RegistrationOpen;

    /// <summary>
    /// Records that this race's results have been published (FR-29). Race itself has
    /// no "Published" status - publication state lives on <c>RaceResult.Status</c>;
    /// this only raises the integration event for the Prediction service.
    /// </summary>
    public void RaiseResultsPublished(Guid winnerHorseId) =>
        RaiseDomainEvent(new RaceResultPublishedDomainEvent(Id, winnerHorseId));
}
