using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.Application.Features.RaceEntries.GetMyHorseResults;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

/// <summary>Horse Owner xem kết quả/xếp hạng/tiền thưởng của ngựa mình (FR-31).</summary>
[ApiController]
[Route("api/owners")]
[Authorize(Roles = "HorseOwner")]
public sealed class OwnersController(ISender sender) : ControllerBase
{
    [HttpGet("me/horses/{horseId:guid}/results")]
    public async Task<IActionResult> GetMyHorseResults(
        Guid horseId,
        [FromQuery] Guid? tournamentId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetMyHorseResultsQuery(horseId, tournamentId, pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }
}
