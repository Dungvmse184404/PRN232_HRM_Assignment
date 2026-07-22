using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Tracks.DeleteTrack;

/// <summary>Admin xóa mềm đường đua (is_active=false). Cuộc đua đã tạo vẫn tham chiếu track_id bình thường.</summary>
public sealed record DeleteTrackCommand(Guid TrackId) : ICommand;
