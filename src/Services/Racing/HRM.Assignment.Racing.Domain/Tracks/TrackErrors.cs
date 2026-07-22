using HRM.Assignment.BuildingBlocks.Domain.Results;

namespace HRM.Assignment.Racing.Domain.Tracks;

public static class TrackErrors
{
    public static Error NotFound(Guid id) =>
        new("Track.NotFound", $"Không tìm thấy đường đua '{id}'.");
}
