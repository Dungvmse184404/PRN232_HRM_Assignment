using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.CancelInvitation;

internal sealed class CancelInvitationHandler(
    IJockeyInvitationRepository invitations,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<CancelInvitationCommand>
{
    public async Task<Result> Handle(CancelInvitationCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerUserId)
            return Result.Failure(Error.Unauthorized("Cần đăng nhập."));

        var invitation = await invitations.GetByIdAsync(command.InvitationId, cancellationToken);
        if (invitation is null)
            return Result.Failure(new Error("JockeyInvitation.NotFound", $"Không tìm thấy lời mời '{command.InvitationId}'."));

        if (invitation.OwnerUserId != ownerUserId)
            return Result.Failure(new Error("JockeyInvitation.Forbidden", "Bạn không có quyền hủy lời mời này."));

        if (invitation.Status != InvitationStatus.Pending)
            return Result.Failure(new Error("JockeyInvitation.WrongStatus", "Chỉ có thể hủy lời mời đang ở trạng thái Pending."));

        invitation.Respond(InvitationStatus.Cancelled);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
