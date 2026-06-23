using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Prizes;

/// <summary>
/// Prize money awarded for a tournament/race/entry (FR-31). Tournament/Race/Entry
/// are optional local FKs; Horse/Owner are cross-service refs.
/// </summary>
public sealed class Prize : AggregateRoot<Guid>
{
    public Guid? TournamentId { get; private set; }
    public Guid? RaceId { get; private set; }
    public Guid? RaceEntryId { get; private set; }
    public Guid HorseId { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public int Rank { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "VND";
    public PrizeStatus Status { get; private set; }
    public DateTime? AwardedAtUtc { get; private set; }

    private Prize() { }

    private Prize(Guid id, Guid? tournamentId, Guid? raceId, Guid? raceEntryId, Guid horseId,
        Guid ownerUserId, int rank, decimal amount, string currency) : base(id)
    {
        TournamentId = tournamentId;
        RaceId = raceId;
        RaceEntryId = raceEntryId;
        HorseId = horseId;
        OwnerUserId = ownerUserId;
        Rank = rank;
        Amount = amount;
        Currency = currency;
        Status = PrizeStatus.Pending;
    }

    public static Prize Award(Guid? tournamentId, Guid? raceId, Guid? raceEntryId, Guid horseId,
        Guid ownerUserId, int rank, decimal amount, string currency = "VND") =>
        new(Guid.NewGuid(), tournamentId, raceId, raceEntryId, horseId, ownerUserId, rank, amount, currency);

    public void MarkPaid() { Status = PrizeStatus.Paid; AwardedAtUtc = DateTime.UtcNow; }
}
