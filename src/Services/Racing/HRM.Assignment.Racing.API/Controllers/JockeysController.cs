using HRM.Assignment.Racing.API.Common;
using HRM.Assignment.Racing.API.Contracts;
using HRM.Assignment.Racing.Application.Features.Jockeys.CancelInvitation;
using HRM.Assignment.Racing.Application.Features.Jockeys.GetAllJockeys;
using HRM.Assignment.Racing.Application.Features.Jockeys.GetInvitationsByHorse;
using HRM.Assignment.Racing.Application.Features.Jockeys.GetMyAssignedRaces;
using HRM.Assignment.Racing.Application.Features.Jockeys.GetMyInvitations;
using HRM.Assignment.Racing.Application.Features.Jockeys.GetMyJockeyProfile;
using HRM.Assignment.Racing.Application.Features.Jockeys.GetMyPerformance;
using HRM.Assignment.Racing.Application.Features.Jockeys.RespondToInvitation;
using HRM.Assignment.Racing.Application.Features.Jockeys.SendInvitation;
using HRM.Assignment.Racing.Application.Features.Jockeys.UpdateJockeyProfile;
using HRM.Assignment.Racing.Application.Features.Jockeys.UpdateJockeyStatus;
using HRM.Assignment.Racing.Application.Features.Jockeys.UpdateMyJockeyProfile;
using HRM.Assignment.Racing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Racing.API.Controllers;

/// <summary>Quản lý Jockey & Lời mời điều khiển ngựa (FR-16 → FR-22).</summary>
[ApiController]
[Route("api/racing/jockeys")]
[Authorize]
public sealed class JockeysController(ISender sender) : ControllerBase
{
    /// <summary>Thuê / chọn jockey & gửi lời mời cho ngựa (FR-16). Horse Owner only.</summary>
    [HttpPost("invitations")]
    [Authorize(Roles = "HorseOwner")]
    public async Task<IActionResult> SendInvitation(SendInvitationRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new SendInvitationCommand(request.RaceId, request.HorseId, request.JockeyUserId, request.Message),
            cancellationToken);
        return result.ToActionResult("Đã gửi lời mời tới jockey thành công.");
    }

    /// <summary>Quản lý danh sách jockey của ngựa / Xem danh sách lời mời đã gửi (FR-17). Horse Owner only.</summary>
    [HttpGet("invitations")]
    [Authorize(Roles = "HorseOwner")]
    public async Task<IActionResult> GetHorseInvitations(
        [FromQuery] Guid? horseId,
        [FromQuery] InvitationStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetInvitationsByHorseQuery(horseId, status, pageNumber, pageSize), 
            cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Hủy lời mời đã gửi cho ngựa (FR-17). Horse Owner only.</summary>
    [HttpDelete("invitations/{id:guid}")]
    [Authorize(Roles = "HorseOwner")]
    public async Task<IActionResult> CancelInvitation(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CancelInvitationCommand(id), cancellationToken);
        return result.ToActionResult("Đã hủy lời mời.");
    }

    /// <summary>Jockey nhận / xem các lời mời điều khiển ngựa của mình (FR-18). Jockey only.</summary>
    [HttpGet("me/invitations")]
    [Authorize(Roles = "Jockey")]
    public async Task<IActionResult> GetMyInvitations(
        [FromQuery] InvitationStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetMyInvitationsQuery(status, pageNumber, pageSize), 
            cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Jockey xác nhận (Accept) hoặc từ chối (Decline) lời mời (FR-19). Accept sẽ tự động xác nhận luôn
    /// jockey vào cuộc đua (gộp FR-20 vào bước này - Horse Owner không cần xác nhận thêm lần nữa).
    /// Jockey only.
    /// </summary>
    [HttpPost("invitations/{id:guid}/respond")]
    [Authorize(Roles = "Jockey")]
    public async Task<IActionResult> RespondInvitation(
        Guid id, 
        [FromBody] RespondToInvitationRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new RespondToInvitationCommand(id, request.Response), 
            cancellationToken);
        return result.ToActionResult("Phản hồi lời mời thành công.");
    }

    /// <summary>Jockey xem cuộc đua được phân công & thông tin ngựa điều khiển (FR-21). Jockey only.</summary>
    [HttpGet("me/races")]
    [Authorize(Roles = "Jockey")]
    public async Task<IActionResult> GetMyAssignedRaces(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetMyAssignedRacesQuery(pageNumber, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Quản lý danh sách jockey toàn hệ thống (FR-22). Admin only.</summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllJockeys(
        [FromQuery] string? search,
        [FromQuery] JockeyStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetAllJockeysQuery(search, status, pageNumber, pageSize), 
            cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Cập nhật trạng thái jockey (FR-22). Admin only.</summary>
    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateJockeyStatus(
        Guid id,
        [FromBody] UpdateJockeyStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateJockeyStatusCommand(id, request.Status), cancellationToken);
        return result.ToActionResult("Cập nhật trạng thái jockey thành công.");
    }

    /// <summary>Admin cập nhật thông tin chi tiết jockey (License, kinh nghiệm, cân nặng) (FR-22).</summary>
    [HttpPut("{id:guid}/profile")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateJockeyProfile(
        Guid id,
        [FromBody] UpdateJockeyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateJockeyProfileCommand(id, request.LicenseNo, request.ExperienceYears, request.WeightKg),
            cancellationToken);
        return result.ToActionResult("Cập nhật thông tin jockey thành công.");
    }

    /// <summary>Jockey xem hồ sơ chi tiết của chính mình. Jockey only.</summary>
    [HttpGet("me/profile")]
    [Authorize(Roles = "Jockey")]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyJockeyProfileQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Jockey tự điền/cập nhật thông tin chi tiết của mình (License, kinh nghiệm, cân nặng). Jockey only.</summary>
    [HttpPut("me/profile")]
    [Authorize(Roles = "Jockey")]
    public async Task<IActionResult> UpdateMyProfile(
        [FromBody] UpdateJockeyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateMyJockeyProfileCommand(request.LicenseNo, request.ExperienceYears, request.WeightKg),
            cancellationToken);
        return result.ToActionResult("Cập nhật hồ sơ jockey thành công.");
    }

    /// <summary>Jockey xem thành tích cá nhân - chỉ tính kết quả đã công bố (FR-32). Jockey only.</summary>
    [HttpGet("me/performance")]
    [Authorize(Roles = "Jockey")]
    public async Task<IActionResult> GetMyPerformance(
        [FromQuery] Guid? tournamentId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyPerformanceQuery(tournamentId), cancellationToken);
        return result.ToActionResult();
    }
}
