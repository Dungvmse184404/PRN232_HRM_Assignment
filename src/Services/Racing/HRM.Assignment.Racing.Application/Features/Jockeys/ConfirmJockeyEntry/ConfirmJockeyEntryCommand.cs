using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.ConfirmJockeyEntry;

/// <summary>FR-20: Horse Owner xác nhận jockey tham gia cuộc đua (sau khi jockey đã Accept).</summary>
public sealed record ConfirmJockeyEntryCommand(Guid InvitationId) : ICommand;
