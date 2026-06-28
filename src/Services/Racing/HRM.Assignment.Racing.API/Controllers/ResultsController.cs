using HRM.Assignment.Racing.Application.Features.Results.ConfirmRaceResult;
using HRM.Assignment.Racing.Application.Features.Results.CreateRaceReport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HRM.Assignment.Racing.API.Controllers;

[ApiController]
[Route("api/results")]
[Authorize(Roles = "Admin,RaceReferee")]
public class ResultsController(ISender sender) : ControllerBase
{
    [HttpPut("{resultId:guid}/confirm")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> ConfirmRaceResult(Guid resultId)
    {
        var result = await sender.Send(new ConfirmRaceResultCommand(resultId));
        return result.IsSuccess ? Ok(new { message = "Xác nhận Kết quả Cuộc đua thành công" }) : BadRequest(result.Error);
    }

    [HttpPost("reports")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> CreateRaceReport([FromBody] CreateRaceReportCommand command)
    {
        var result = await sender.Send(command);
        return result.IsSuccess ? Ok(new { message = "Lập Biên bản Cuộc đua thành công" }) : BadRequest(result.Error);
    }
}
