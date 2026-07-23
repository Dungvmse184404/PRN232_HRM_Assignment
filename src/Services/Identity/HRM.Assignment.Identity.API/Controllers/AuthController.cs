using HRM.Assignment.Identity.API.Common;
using HRM.Assignment.Identity.API.Contracts;
using HRM.Assignment.Identity.Application.Features.Auth.Login;
using HRM.Assignment.Identity.Application.Features.Auth.Register;
using HRM.Assignment.Identity.Application.Features.Auth.RefreshToken;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Assignment.Identity.API.Controllers;

[ApiController]
[Route("api/identity/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Register a new account - Active immediately (FR-01).</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(request.Email, request.Password, request.FullName, request.Phone, request.Roles);
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult("Đăng ký thành công.");
    }

    /// <summary>Log in with email + password, returning a JWT + refresh token (FR-02).</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        return result.ToActionResult("Đăng nhập thành công.");
    }

    /// <summary>Exchange a refresh token for a fresh token pair (FR-02).</summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RefreshTokenCommand(request.RefreshToken), cancellationToken);
        return result.ToActionResult();
    }
}
