using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Tracks.RestoreTrack;

/// <summary>Admin khôi phục đường đua đã xóa mềm.</summary>
public sealed record RestoreTrackCommand(Guid TrackId) : ICommand;
