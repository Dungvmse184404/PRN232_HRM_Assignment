using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.RaceEntries.ApproveEntry;
using HRM.Assignment.Racing.Application.Features.RaceEntries.ConfirmHorseEntry;
using HRM.Assignment.Racing.Application.Features.RaceEntries.GetHorseSchedule;
using HRM.Assignment.Racing.Application.Features.RaceEntries.RegisterHorse;
using HRM.Assignment.Racing.Application.Features.RaceEntries.RejectEntry;
using HRM.Assignment.Racing.Application.Features.RaceEntries.WithdrawEntry;
using HRM.Assignment.Racing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

/// <summary>Horse owner race registration, schedule view & confirmation (FR-13/14/15).</summary>
[ApiController]
[Route("api/racing/entries")]
[Authorize]
public sealed class RaceEntriesController(ISender sender) : ControllerBase
{
    /// <summary>Register a horse for a race (FR-13). Horse Owner only.</summary>
    [HttpPost]
    [Authorize(Roles = "HorseOwner")]
    public async Task<IActionResult> Register(RegisterHorseRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterHorseCommand(request.RaceId, request.HorseId), cancellationToken);
        return result.ToActionResult("Đã đăng ký ngựa tham gia cuộc đua.");
    }

    /// <summary>View race entries / horse schedule (FR-14). Scoped by role in handler.</summary>
    [HttpGet]
    public async Task<IActionResult> GetEntries(
        [FromQuery] Guid? raceId,
        [FromQuery] Guid? horseId,
        [FromQuery] EntryStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetHorseScheduleQuery(raceId, horseId, status, pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Admin approves a race entry (Registered → Approved) so Owner can confirm (FR-15).</summary>
    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ApproveEntryCommand(id), cancellationToken);
        return result.ToActionResult("Đã duyệt đăng ký tham gia.");
    }

    /// <summary>Admin rejects a race entry (Registered → Rejected) (FR-15).</summary>
    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reject(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RejectEntryCommand(id), cancellationToken);
        return result.ToActionResult("Đã từ chối đăng ký tham gia.");
    }

    /// <summary>Horse Owner confirms their horse's participation (Approved → Confirmed) (FR-15).</summary>
    [HttpPost("{id:guid}/confirm")]
    [Authorize(Roles = "HorseOwner")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ConfirmHorseEntryCommand(id), cancellationToken);
        return result.ToActionResult("Đã xác nhận tham gia.");
    }

    /// <summary>Horse Owner withdraws their entry (Registered/Approved → Withdrawn) (FR-15).</summary>
    [HttpPost("{id:guid}/withdraw")]
    [Authorize(Roles = "HorseOwner")]
    public async Task<IActionResult> Withdraw(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new WithdrawEntryCommand(id), cancellationToken);
        return result.ToActionResult("Đã rút đăng ký tham gia.");
    }
}
