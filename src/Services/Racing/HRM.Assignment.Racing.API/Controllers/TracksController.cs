using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Tracks.CreateTrack;
using HRM.Assignment.Racing.Application.Features.Tracks.DeleteTrack;
using HRM.Assignment.Racing.Application.Features.Tracks.GetTracks;
using HRM.Assignment.Racing.Application.Features.Tracks.RestoreTrack;
using HRM.Assignment.Racing.Application.Features.Tracks.UpdateTrack;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

/// <summary>Đường đua dùng cho việc tạo cuộc đua (design §4).</summary>
[ApiController]
[Route("api/racing/tracks")]
public sealed class TracksController(ISender sender) : ControllerBase
{
    /// <summary>Xem danh sách đường đua - any role. Admin có thể truyền includeInactive=true để xem cả track đã xóa mềm.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetTracksQuery(includeInactive), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin tạo đường đua mới.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateTrackRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateTrackCommand(request.Name, request.LengthM, request.SurfaceType, request.Location), cancellationToken);
        return result.ToActionResult("Đã tạo đường đua.");
    }

    /// <summary>Admin sửa thông tin đường đua.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateTrackRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateTrackCommand(id, request.Name, request.LengthM, request.SurfaceType, request.Location), cancellationToken);
        return result.ToActionResult("Đã cập nhật đường đua.");
    }

    /// <summary>Admin xóa mềm đường đua.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteTrackCommand(id), cancellationToken);
        return result.ToActionResult("Đã xóa đường đua.");
    }

    /// <summary>Admin khôi phục đường đua đã xóa mềm.</summary>
    [HttpPost("{id:guid}/restore")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RestoreTrackCommand(id), cancellationToken);
        return result.ToActionResult("Đã khôi phục đường đua.");
    }
}
