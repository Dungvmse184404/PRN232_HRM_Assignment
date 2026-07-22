using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Tracks.UpdateTrack;

/// <summary>Admin sửa thông tin đường đua.</summary>
public sealed record UpdateTrackCommand(
    Guid TrackId,
    string Name,
    int LengthM,
    string? SurfaceType,
    string? Location) : ICommand<TrackDto>;
