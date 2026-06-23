using HRM.Assignment.Horse.API.Common;
using HRM.Assignment.Horse.API.Contracts;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Features.Horses.AddDocument;
using HRM.Assignment.Horse.Application.Features.Horses.ChangeHorseStatus;
using HRM.Assignment.Horse.Application.Features.Horses.CreateHorse;
using HRM.Assignment.Horse.Application.Features.Horses.DeleteHorse;
using HRM.Assignment.Horse.Application.Features.Horses.GetHorseById;
using HRM.Assignment.Horse.Application.Features.Horses.GetHorses;
using HRM.Assignment.Horse.Application.Features.Horses.RemoveDocument;
using HRM.Assignment.Horse.Application.Features.Horses.UpdateHorse;
using HRM.Assignment.Horse.Domain.Horses.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Horse.API.Controllers;

/// <summary>Horse profile management for the owner (FR-06..08). Requires authentication.</summary>
[ApiController]
[Route("api/horse/horses")]
[Authorize]
public sealed class HorsesController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private const string AdminRole = "Admin";

    /// <summary>
    /// Lists horses (FR-06). By default returns the caller's own horses;
    /// an Admin may pass <c>all=true</c> to see every owner's horses or
    /// <c>ownerUserId</c> to filter by a specific owner.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetHorses(
        [FromQuery] string? search,
        [FromQuery] HorseStatus? status,
        [FromQuery] bool includeInactive = false,
        [FromQuery] bool all = false,
        [FromQuery] Guid? ownerUserId = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var isAdmin = currentUser.IsInRole(AdminRole);

        // Non-admins are always scoped to their own horses.
        Guid? owner = isAdmin
            ? (all ? null : ownerUserId ?? currentUser.UserId)
            : currentUser.UserId;

        var result = await sender.Send(
            new GetHorsesQuery(owner, search, status, includeInactive, pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetHorseByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Register a new horse (FR-06).</summary>
    [HttpPost]
    public async Task<IActionResult> Create(CreateHorseRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateHorseCommand(
            request.Name, request.Gender, request.DateOfBirth,
            request.Breed, request.Color, request.WeightKg, request.HeightCm), cancellationToken);
        return result.ToActionResult("Đã tạo hồ sơ ngựa.");
    }

    /// <summary>Update a horse's details (FR-07).</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateHorseRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateHorseCommand(
            id, request.Name, request.Gender, request.DateOfBirth,
            request.Breed, request.Color, request.WeightKg, request.HeightCm), cancellationToken);
        return result.ToActionResult("Đã cập nhật hồ sơ ngựa.");
    }

    /// <summary>Mark a horse Active/Retired (FR-07).</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ChangeHorseStatusCommand(id, request.Status), cancellationToken);
        return result.ToActionResult("Đã cập nhật trạng thái.");
    }

    /// <summary>Soft-delete a horse (FR-07).</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteHorseCommand(id), cancellationToken);
        return result.ToActionResult("Đã xóa ngựa.");
    }

    /// <summary>Attach a document to a horse (FR-08).</summary>
    [HttpPost("{id:guid}/documents")]
    public async Task<IActionResult> AddDocument(Guid id, AddDocumentRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AddHorseDocumentCommand(id, request.DocType, request.FileUrl), cancellationToken);
        return result.ToActionResult("Đã thêm giấy tờ.");
    }

    /// <summary>Remove a document from a horse (FR-08).</summary>
    [HttpDelete("{id:guid}/documents/{documentId:guid}")]
    public async Task<IActionResult> RemoveDocument(Guid id, Guid documentId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RemoveHorseDocumentCommand(id, documentId), cancellationToken);
        return result.ToActionResult("Đã xóa giấy tờ.");
    }
}
