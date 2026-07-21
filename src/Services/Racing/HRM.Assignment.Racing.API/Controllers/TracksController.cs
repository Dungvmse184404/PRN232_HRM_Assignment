using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Features.Tracks.CreateTrack;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

[ApiController]
[Route("api/racing/tracks")]
public sealed class TracksController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromServices] ITrackRepository tracks, CancellationToken cancellationToken)
    {
        var result = await tracks.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateTrackRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateTrackCommand(request.Name, request.LengthM, request.SurfaceType, request.Location), cancellationToken);
        return result.ToActionResult("Đã tạo đường đua.");
    }
}
