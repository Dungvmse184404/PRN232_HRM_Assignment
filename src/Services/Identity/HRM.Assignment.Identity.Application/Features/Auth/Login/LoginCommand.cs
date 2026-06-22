using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;

namespace HRM.Assignment.Identity.Application.Features.Auth.Login;

/// <summary>Email + password login, issuing JWT + refresh token (FR-02).</summary>
public sealed record LoginCommand(string Email, string Password) : ICommand<AuthResponse>;
