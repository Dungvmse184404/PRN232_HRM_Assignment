using HRM.Assignment.BuildingBlocks.Domain.Abstractions;

namespace HRM.Assignment.Racing.Domain.Tracks;

/// <summary>A race track / course (design §4).</summary>
public sealed class Track : AggregateRoot<Guid>, ISoftDeletable
{
    public string Name { get; private set; } = default!;
    public int LengthM { get; private set; }
    public string? SurfaceType { get; private set; }
    public string? Location { get; private set; }
    public bool IsActive { get; private set; }

    private Track() { }

    private Track(Guid id, string name, int lengthM, string? surfaceType, string? location) : base(id)
    {
        Name = name;
        LengthM = lengthM;
        SurfaceType = surfaceType;
        Location = location;
        IsActive = true;
    }

    public static Track Create(string name, int lengthM, string? surfaceType, string? location) =>
        new(Guid.NewGuid(), name, lengthM, surfaceType, location);

    public void UpdateDetails(string name, int lengthM, string? surfaceType, string? location)
    {
        Name = name;
        LengthM = lengthM;
        SurfaceType = surfaceType;
        Location = location;
    }

    /// <summary>Soft-deletes the track (ADR-0004). Existing races keep referencing it by id.</summary>
    public void SoftDelete() => IsActive = false;

    public void Restore() => IsActive = true;
}
