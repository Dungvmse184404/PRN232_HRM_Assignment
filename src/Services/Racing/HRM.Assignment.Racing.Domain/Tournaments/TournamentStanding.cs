using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Racing.Domain.Tournaments;

/// <summary>
/// Denormalized leaderboard row per tournament, updated from race_results
/// (FR-30/32). HorseId is a cross-service ref to Horse; JockeyId is a local FK.
/// </summary>
public sealed class TournamentStanding : AggregateRoot<Guid>
{
    public Guid TournamentId { get; private set; }
    public Guid? HorseId { get; private set; }
    public Guid? JockeyId { get; private set; }
    public int Points { get; private set; }
    public int Wins { get; private set; }
    public int? Rank { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    private TournamentStanding() { }

    public TournamentStanding(Guid id, Guid tournamentId, Guid? horseId, Guid? jockeyId) : base(id)
    {
        TournamentId = tournamentId;
        HorseId = horseId;
        JockeyId = jockeyId;
    }

    public void Update(int points, int wins, int? rank)
    {
        Points = points;
        Wins = wins;
        Rank = rank;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
