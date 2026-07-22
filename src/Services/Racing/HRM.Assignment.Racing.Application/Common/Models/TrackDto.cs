using HRM.Assignment.Racing.Domain.Tracks;

namespace HRM.Assignment.Racing.Application.Common.Models;

public sealed record TrackDto(
    Guid Id,
    string Name,
    int LengthM,
    string? SurfaceType,
    string? Location,
    bool IsActive)
{
    public static TrackDto FromTrack(Track t) =>
        new(t.Id, t.Name, t.LengthM, t.SurfaceType, t.Location, t.IsActive);
}
