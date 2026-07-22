using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Tournaments.ChangeTournamentStatus;
using HRM.Assignment.Racing.Application.Features.Tournaments.CreateTournament;
using HRM.Assignment.Racing.Application.Features.Tournaments.DeleteTournament;
using HRM.Assignment.Racing.Application.Features.Tournaments.GetTournamentById;
using HRM.Assignment.Racing.Application.Features.Tournaments.GetTournaments;
using HRM.Assignment.Racing.Application.Features.Tournaments.GetTournamentStandings;
using HRM.Assignment.Racing.Application.Features.Tournaments.UpdateTournament;
using HRM.Assignment.Racing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

/// <summary>Tournament management (FR-09). Create/update requires Admin role.</summary>
[ApiController]
[Route("api/racing/tournaments")]
public sealed class TournamentsController(ISender sender) : ControllerBase
{
    /// <summary>List tournaments — any role may view (FR-11).</summary>
    [HttpGet]
    public async Task<IActionResult> GetTournaments(
        [FromQuery] string? search,
        [FromQuery] TournamentStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetTournamentsQuery(search, status, pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Get a single tournament by id (FR-11).</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTournamentByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin creates a tournament (FR-09).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateTournamentRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateTournamentCommand(
            request.Name, request.Description, request.Location,
            request.StartDate, request.EndDate), cancellationToken);
        return result.ToActionResult("Đã tạo giải đấu.");
    }

    /// <summary>Admin updates a tournament (FR-09).</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateTournamentRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateTournamentCommand(
            id, request.Name, request.Description, request.Location,
            request.StartDate, request.EndDate, request.TotalPrizePool), cancellationToken);
        return result.ToActionResult("Đã cập nhật giải đấu.");
    }

    /// <summary>Admin changes tournament status: Draft → Published → Ongoing → Finished (FR-09).</summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ChangeTournamentStatusCommand(id, request.Status), cancellationToken);
        return result.ToActionResult("Đã cập nhật trạng thái giải đấu.");
    }

    /// <summary>Admin soft-deletes a Draft tournament (FR-09). Race phải = 0.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteTournamentCommand(id), cancellationToken);
        return result.ToActionResult("Đã xóa giải đấu.");
    }

    /// <summary>Bảng xếp hạng giải đấu — theo ngựa (FR-30). Bất kỳ role nào cũng xem được.</summary>
    [HttpGet("{id:guid}/standings")]
    public async Task<IActionResult> GetStandings(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTournamentStandingsQuery(id), cancellationToken);
        return result.ToActionResult();
    }
}
