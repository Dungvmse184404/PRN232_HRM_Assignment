using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.CancelInvitation;

/// <summary>FR-17: Horse Owner hủy lời mời jockey đã gửi.</summary>
public sealed record CancelInvitationCommand(Guid InvitationId) : ICommand;
