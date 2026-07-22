using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Races.ChangeRaceStatus;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Application.Features.Races.DeleteRace;
using HRM.Assignment.Racing.Application.Features.Races.GetRaceById;
using HRM.Assignment.Racing.Application.Features.Races.GetRaceLiveStatus;
using HRM.Assignment.Racing.Application.Features.Races.GetRaces;
using HRM.Assignment.Racing.Application.Features.Races.UpdateRace;
using HRM.Assignment.Racing.Application.Features.Results.GetRaceResults;
using HRM.Assignment.Racing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

/// <summary>Race scheduling (FR-10) and race details view (FR-12).</summary>
[ApiController]
[Route("api/racing/races")]
public sealed class RacesController(ISender sender) : ControllerBase
{
    /// <summary>List races — any role (FR-11/12).</summary>
    [HttpGet]
    public async Task<IActionResult> GetRaces(
        [FromQuery] Guid? tournamentId,
        [FromQuery] string? search,
        [FromQuery] RaceStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetRacesQuery(tournamentId, search, status, pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Get race details including rounds (FR-12).</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRaceByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin creates a race with rounds (FR-10).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateRaceRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateRaceCommand(
            request.TournamentId, request.TrackId, request.Name,
            request.ScheduledStart, request.ScheduledEnd,
            request.DistanceM, request.MaxHorses, request.RegistrationDeadline,
            request.Rounds ?? new List<CreateRaceRoundItem>()), cancellationToken);
        return result.ToActionResult("Đã tạo cuộc đua.");
    }

    /// <summary>Admin updates a race (FR-10) — bao gồm đồng bộ danh sách vòng đua.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateRaceRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateRaceCommand(
            id, request.Name, request.ScheduledStart, request.ScheduledEnd,
            request.DistanceM, request.MaxHorses, request.RegistrationDeadline,
            request.Rounds ?? new List<CreateRaceRoundItem>()), cancellationToken);
        return result.ToActionResult("Đã cập nhật cuộc đua.");
    }

    /// <summary>Admin soft-deletes a Scheduled race with no entries (FR-09/10).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteRaceCommand(id), cancellationToken);
        return result.ToActionResult("Đã xóa cuộc đua.");
    }

    /// <summary>Admin changes race status: Scheduled → RegistrationOpen → RegistrationClosed → Ongoing → Finished (FR-10).</summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeRaceStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ChangeRaceStatusCommand(id, request.Status), cancellationToken);
        return result.ToActionResult("Đã cập nhật trạng thái cuộc đua.");
    }

    /// <summary>Xem kết quả cuộc đua (FR-30). Spectator chỉ xem khi đã công bố; Admin/referee được phân công xem được cả bản chưa công bố.</summary>
    [HttpGet("{raceId:guid}/results")]
    public async Task<IActionResult> GetResults(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRaceResultsQuery(raceId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Theo dõi trạng thái cuộc đua theo thời gian thực — polling tối thiểu (FR-25).</summary>
    [HttpGet("{raceId:guid}/live-status")]
    public async Task<IActionResult> GetLiveStatus(Guid raceId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRaceLiveStatusQuery(raceId), cancellationToken);
        return result.ToActionResult();
    }
}
