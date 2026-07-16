using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Results.ConfirmRaceResult;
using HRM.Assignment.Racing.Application.Features.Results.CreateRaceReport;
using HRM.Assignment.Racing.Application.Features.Results.PublishRaceResults;
using HRM.Assignment.Racing.Application.Features.Results.RecordRaceResults;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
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

    [HttpPost("record")]
    [Authorize(Roles = "RaceReferee")]
    public async Task<IActionResult> RecordResults(RecordRaceResultsCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult("Ghi nhận kết quả cuộc đua thành công.");
    }

    /// <summary>Admin công bố kết quả chính thức của cuộc đua kèm tiền thưởng (FR-29). Admin only.</summary>
    [HttpPost("{raceId:guid}/publish")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> PublishRaceResults(
        Guid raceId, PublishRaceResultsRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new PublishRaceResultsCommand(raceId, request.Note, request.Prizes), cancellationToken);
        return result.ToActionResult("Đã công bố kết quả cuộc đua.");
    }
}
