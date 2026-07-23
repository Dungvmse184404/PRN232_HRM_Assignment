using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Horse.Domain.Horses;

/// <summary>
/// A document attached to a horse - pedigree, vaccination, ownership, etc.
/// (FR-08). Child entity of the <see cref="Horse"/> aggregate.
/// </summary>
public sealed class HorseDocument : Entity<Guid>
{
    public Guid HorseId { get; private set; }
    public string DocType { get; private set; } = default!;
    public string FileUrl { get; private set; } = default!;
    public DateTime UploadedAtUtc { get; private set; }

    // Required by EF Core.
    private HorseDocument() { }

    internal HorseDocument(Guid id, Guid horseId, string docType, string fileUrl)
        : base(id)
    {
        HorseId = horseId;
        DocType = docType;
        FileUrl = fileUrl;
        UploadedAtUtc = DateTime.UtcNow;
    }
}
