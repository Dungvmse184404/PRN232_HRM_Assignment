using HRM.Assignment.Racing.Application.Common.Messaging;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.ConfirmJockeyEntry;

/// <summary>
/// KHÔNG CÒN DÙNG: bước xác nhận riêng của Horse Owner đã được gộp vào RespondToInvitation
/// (jockey Accept = tự động Confirmed luôn, không cần Horse Owner xác nhận thêm lần nữa).
/// Không có controller endpoint nào gọi lệnh này nữa; giữ lại file vì không thể xoá trong sandbox.
/// </summary>
public sealed record ConfirmJockeyEntryCommand(Guid InvitationId) : ICommand;
