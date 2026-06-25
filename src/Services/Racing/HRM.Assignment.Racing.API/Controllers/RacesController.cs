using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Application.Features.Races.GetRaceById;
using HRM.Assignment.Racing.Application.Features.Races.GetRaces;
using HRM.Assignment.Racing.Application.Features.Races.UpdateRace;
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
}
