using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Races;

/// <summary>A single race within a tournament, run on a track (FR-10/12).</summary>
public sealed class Race : AggregateRoot<Guid>
{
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

    public void ChangeStatus(RaceStatus status) => Status = status;
}
