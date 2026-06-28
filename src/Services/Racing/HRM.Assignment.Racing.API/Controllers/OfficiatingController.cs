using HRM.Assignment.Racing.Application.Features.Officiating.AssignReferee;
using HRM.Assignment.Racing.Application.Features.Officiating.CreateInspection;
using HRM.Assignment.Racing.Application.Features.Officiating.RecordViolation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HRM.Assignment.Racing.API.Controllers;

[ApiController]
[Route("api/officiating")]
[Authorize(Roles = "Admin,RaceReferee")]
public class OfficiatingController(ISender sender) : ControllerBase
{
    [HttpPost("races/{raceId:guid}/referees")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignReferee(Guid raceId, [FromBody] AssignRefereeRequest request)
    {
        var result = await sender.Send(new AssignRefereeCommand(raceId, request.RefereeUserId));
        return result.IsSuccess ? Ok(new { message = "Phân công Trọng tài thành công" }) : BadRequest(result.Error);
    }

    [HttpPost("inspections")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> CreateInspection([FromBody] CreateInspectionCommand command)
    {
        var result = await sender.Send(command);
        return result.IsSuccess ? Ok(new { message = "Ghi nhận Thanh tra ngựa thành công" }) : BadRequest(result.Error);
    }

    [HttpPost("violations")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> RecordViolation([FromBody] RecordViolationCommand command)
    {
        var result = await sender.Send(command);
        return result.IsSuccess ? Ok(new { message = "Ghi nhận Vi phạm thành công" }) : BadRequest(result.Error);
    }

    [HttpGet("races/assigned")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> GetAssignedRaces([FromServices] HRM.Assignment.Racing.Application.Common.Abstractions.IOfficiatingQueries queries, [FromServices] HRM.Assignment.Racing.Application.Common.Abstractions.ICurrentUser currentUser)
    {
        if (currentUser.UserId is not { } userId) return Unauthorized();
        var races = await queries.GetAssignedRacesAsync(userId);
        return Ok(races);
    }
}

public record AssignRefereeRequest(Guid RefereeUserId);
