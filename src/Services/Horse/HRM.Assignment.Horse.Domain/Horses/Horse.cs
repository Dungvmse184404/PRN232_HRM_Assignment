using HRM.Assignment.BuildingBlocks.Domain.Abstractions;
using HRM.Assignment.Horse.Domain.Horses.Enums;
using HRM.Assignment.Horse.Domain.Horses.Events;

namespace HRM.Assignment.Horse.Domain.Horses;

/// <summary>
/// A horse profile owned and self-managed by a Horse Owner (FR-06..08).
/// No approval step (ADR-0003); deletion is a soft delete (ADR-0004).
/// <c>OwnerUserId</c> is a cross-service reference to Identity — no FK.
/// </summary>
public sealed class Horse : AggregateRoot<Guid>
{
    private readonly List<HorseDocument> _documents = new();

    public Guid OwnerUserId { get; private set; }
    public string Name { get; private set; } = default!;
    public HorseGender Gender { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public string? Breed { get; private set; }
    public string? Color { get; private set; }
    public decimal? WeightKg { get; private set; }
    public decimal? HeightCm { get; private set; }
    public HorseStatus Status { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<HorseDocument> Documents => _documents.AsReadOnly();

    // Required by EF Core.
    private Horse() { }

    private Horse(
        Guid id, Guid ownerUserId, string name, HorseGender gender,
        DateOnly? dateOfBirth, string? breed, string? color, decimal? weightKg, decimal? heightCm)
        : base(id)
    {
        OwnerUserId = ownerUserId;
        Name = name;
        Gender = gender;
        DateOfBirth = dateOfBirth;
        Breed = breed;
        Color = color;
        WeightKg = weightKg;
        HeightCm = heightCm;
        Status = HorseStatus.Active;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public static Horse Register(
        Guid ownerUserId, string name, HorseGender gender,
        DateOnly? dateOfBirth, string? breed, string? color, decimal? weightKg, decimal? heightCm)
    {
        var horse = new Horse(Guid.NewGuid(), ownerUserId, name, gender, dateOfBirth, breed, color, weightKg, heightCm);
        horse.RaiseDomainEvent(new HorseRegisteredDomainEvent(horse.Id, ownerUserId, name));
        return horse;
    }

    /// <summary>Updates the editable profile fields (FR-07).</summary>
    public void UpdateDetails(
        string name, HorseGender gender,
        DateOnly? dateOfBirth, string? breed, string? color, decimal? weightKg, decimal? heightCm)
    {
        Name = name;
        Gender = gender;
        DateOfBirth = dateOfBirth;
        Breed = breed;
        Color = color;
        WeightKg = weightKg;
        HeightCm = heightCm;
        Touch();
    }

    public void ChangeStatus(HorseStatus status)
    {
        if (Status == status)
            return;

        Status = status;
        Touch();
    }

    /// <summary>Soft-deletes the horse and notifies Racing to cascade (ADR-0004).</summary>
    public void SoftDelete()
    {
        if (!IsActive)
            return;

        IsActive = false;
        Touch();
        RaiseDomainEvent(new HorseDeletedDomainEvent(Id, OwnerUserId));
    }

    public HorseDocument AddDocument(string docType, string fileUrl)
    {
        var document = new HorseDocument(Guid.NewGuid(), Id, docType, fileUrl);
        _documents.Add(document);
        Touch();
        return document;
    }

    public bool RemoveDocument(Guid documentId)
    {
        var document = _documents.FirstOrDefault(d => d.Id == documentId);
        if (document is null)
            return false;

        _documents.Remove(document);
        Touch();
        return true;
    }

    private void Touch() => UpdatedAtUtc = DateTime.UtcNow;
}
