using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Results.ConfirmRaceResult;
using HRM.Assignment.Racing.Application.Features.Results.CreateRaceReport;
using HRM.Assignment.Racing.Application.Features.Results.GetRaceResultsForReferee;
using HRM.Assignment.Racing.Application.Features.Results.GetRoundResults;
using HRM.Assignment.Racing.Application.Features.Results.PublishRaceResults;
using HRM.Assignment.Racing.Application.Features.Results.RecordRaceResults;
using HRM.Assignment.Racing.Application.Features.Results.RecordRoundResults;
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
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> RecordResults(RecordRaceResultsCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult("Ghi nhận kết quả cuộc đua thành công.");
    }

    /// <summary>Referee/Admin xem danh sách kết quả (kèm Id thật) của cuộc đua để ghi nhận/xác nhận (FR-27).</summary>
    [HttpGet("races/{raceId:guid}")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> GetRaceResultsForReferee(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRaceResultsForRefereeQuery(raceId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Ghi nhận/sửa thứ tự về đích của MỘT vòng đua. Điểm vòng (100/50/25/15/10/0) được tự tính, rồi cộng
    /// dồn thành hạng của cả cuộc đua. Cả Admin lẫn Referee được phân công đều được gọi.
    /// </summary>
    [HttpPost("rounds/record")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> RecordRoundResults(RecordRoundResultsCommand command, CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult("Ghi nhận kết quả vòng đua thành công.");
    }

    /// <summary>Xem kết quả theo từng vòng đua + bảng tổng điểm/hạng cộng dồn của cuộc đua (FR round-results).</summary>
    [HttpGet("races/{raceId:guid}/rounds")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> GetRoundResults(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRoundResultsQuery(raceId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin hoặc RaceReferee chốt/công bố kết quả chính thức của cuộc đua kèm tiền thưởng (FR-29).</summary>
    [HttpPost("{raceId:guid}/publish")]
    [Authorize(Roles = "Admin,RaceReferee")]
    public async Task<IActionResult> PublishRaceResults(
        Guid raceId, PublishRaceResultsRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new PublishRaceResultsCommand(raceId, request.Note, request.Prizes), cancellationToken);
        return result.ToActionResult("Đã công bố kết quả cuộc đua.");
    }
}
