using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Races.AddRaceRound;
using HRM.Assignment.Racing.Application.Features.Races.ChangeRaceStatus;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Application.Features.Races.GetRaceById;
using HRM.Assignment.Racing.Application.Features.Races.GetRaceLiveStatus;
using HRM.Assignment.Racing.Application.Features.Races.GetRaces;
using HRM.Assignment.Racing.Application.Features.Races.RemoveRaceRound;
using HRM.Assignment.Racing.Application.Features.Races.UpdateRace;
using HRM.Assignment.Racing.Application.Features.Races.UpdateRaceRound;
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

    /// <summary>Admin updates a race (FR-10).</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateRaceRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateRaceCommand(
            id, request.Name, request.ScheduledStart, request.ScheduledEnd,
            request.DistanceM, request.MaxHorses, request.RegistrationDeadline), cancellationToken);
        return result.ToActionResult("Đã cập nhật cuộc đua.");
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

    /// <summary>Admin thêm 1 vòng đua vào cuộc đua đã tồn tại (FR-10).</summary>
    [HttpPost("{raceId:guid}/rounds")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddRound(Guid raceId, AddRaceRoundRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new AddRaceRoundCommand(raceId, request.RoundNumber, request.Name, request.ScheduledTime), cancellationToken);
        return result.ToActionResult("Đã thêm vòng đua.");
    }

    /// <summary>Admin sửa 1 vòng đua (FR-10).</summary>
    [HttpPut("{raceId:guid}/rounds/{roundId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateRound(
        Guid raceId, Guid roundId, UpdateRaceRoundRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateRaceRoundCommand(
            raceId, roundId, request.RoundNumber, request.Name, request.ScheduledTime), cancellationToken);
        return result.ToActionResult("Đã cập nhật vòng đua.");
    }

    /// <summary>Admin xóa 1 vòng đua (FR-10).</summary>
    [HttpDelete("{raceId:guid}/rounds/{roundId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveRound(Guid raceId, Guid roundId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RemoveRaceRoundCommand(raceId, roundId), cancellationToken);
        return result.ToActionResult("Đã xóa vòng đua.");
    }
}
