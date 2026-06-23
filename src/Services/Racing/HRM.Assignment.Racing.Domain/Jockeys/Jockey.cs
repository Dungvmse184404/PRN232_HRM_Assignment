using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Jockeys;

/// <summary>
/// A jockey, created automatically when a user takes the Jockey role
/// (via the UserRegistered/UserRoleAssigned integration events). FR-16/22.
/// <see cref="UserId"/> is a cross-service ref to Identity (unique).
/// </summary>
public sealed class Jockey : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public string FullName { get; private set; } = default!;
    public string? LicenseNo { get; private set; }
    public int? ExperienceYears { get; private set; }
    public decimal? WeightKg { get; private set; }
    public JockeyStatus Status { get; private set; }
    public int TotalRaces { get; private set; }
    public int TotalWins { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Jockey() { }

    private Jockey(Guid id, Guid userId, string fullName) : base(id)
    {
        UserId = userId;
        FullName = fullName;
        Status = JockeyStatus.Active;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static Jockey Create(Guid userId, string fullName) => new(Guid.NewGuid(), userId, fullName);

    public void UpdateProfile(string? licenseNo, int? experienceYears, decimal? weightKg)
    {
        LicenseNo = licenseNo;
        ExperienceYears = experienceYears;
        WeightKg = weightKg;
    }

    public void ChangeStatus(JockeyStatus status) => Status = status;
    public void RecordRace(bool won) { TotalRaces++; if (won) TotalWins++; }
}
