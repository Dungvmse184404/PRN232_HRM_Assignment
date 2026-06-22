using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Features.Auth.Register;

/// <summary>
/// Self-registration (FR-01). Only HorseOwner/Jockey/Spectator may be
/// chosen here; Admin and RaceReferee are granted by an admin (FR-05).
/// </summary>
public sealed record RegisterCommand(
    string Email,
    string Password,
    string FullName,
    string? Phone,
    IReadOnlyList<Role> Roles) : ICommand<UserDto>;
