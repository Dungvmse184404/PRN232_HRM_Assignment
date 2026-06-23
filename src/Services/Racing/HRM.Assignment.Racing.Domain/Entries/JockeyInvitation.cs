using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Domain.Entries;

/// <summary>
/// An owner's invitation for a jockey to ride a horse in a race
/// (FR-16/18/19/20). JockeyId is a local FK; Horse/Owner are cross-service refs.
/// </summary>
public sealed class JockeyInvitation : AggregateRoot<Guid>, ISoftDeletable
{
    public Guid RaceId { get; private set; }
    public Guid HorseId { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public Guid JockeyId { get; private set; }
    public InvitationStatus Status { get; private set; }
    public string? Message { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime InvitedAtUtc { get; private set; }
    public DateTime? RespondedAtUtc { get; private set; }

    private JockeyInvitation() { }

    private JockeyInvitation(Guid id, Guid raceId, Guid horseId, Guid ownerUserId, Guid jockeyId, string? message) : base(id)
    {
        RaceId = raceId;
        HorseId = horseId;
        OwnerUserId = ownerUserId;
        JockeyId = jockeyId;
        Message = message;
        Status = InvitationStatus.Pending;
        IsActive = true;
        InvitedAtUtc = DateTime.UtcNow;
    }

    public static JockeyInvitation Send(Guid raceId, Guid horseId, Guid ownerUserId, Guid jockeyId, string? message) =>
        new(Guid.NewGuid(), raceId, horseId, ownerUserId, jockeyId, message);

    public void Respond(InvitationStatus status) { Status = status; RespondedAtUtc = DateTime.UtcNow; }

    /// <summary>Soft-delete when the underlying horse is deleted (HorseDeleted cascade).</summary>
    public void Deactivate() => IsActive = false;
}
