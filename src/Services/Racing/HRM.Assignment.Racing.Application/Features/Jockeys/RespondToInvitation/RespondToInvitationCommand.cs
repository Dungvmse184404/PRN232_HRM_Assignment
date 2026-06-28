using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.RespondToInvitation;

/// <summary>FR-19: Jockey xác nhận hoặc từ chối lời mời điều khiển ngựa.</summary>
public sealed record RespondToInvitationCommand(
    Guid InvitationId,
    InvitationStatus Response) : ICommand;
