using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.SendInvitation;

/// <summary>FR-16: Horse Owner thuê jockey và gửi lời mời điều khiển ngựa trong cuộc đua.</summary>
public sealed record SendInvitationCommand(
    Guid RaceId,
    Guid HorseId,
    Guid JockeyUserId,
    string? Message) : ICommand<JockeyInvitationDto>;
