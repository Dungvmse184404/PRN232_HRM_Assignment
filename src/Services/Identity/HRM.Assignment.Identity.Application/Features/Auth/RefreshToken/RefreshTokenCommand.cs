using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;

namespace HRM.Assignment.Identity.Application.Features.Auth.RefreshToken;

/// <summary>Exchanges a valid refresh token for a fresh token pair (FR-02).</summary>
public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AuthResponse>;
