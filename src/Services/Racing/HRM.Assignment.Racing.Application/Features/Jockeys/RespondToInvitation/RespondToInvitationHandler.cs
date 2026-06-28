using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Jockeys;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.RespondToInvitation;

internal sealed class RespondToInvitationHandler(
    IJockeyInvitationRepository invitations,
    IJockeyRepository jockeys,
    IRaceEntryRepository entries,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<RespondToInvitationCommand>
{
    public async Task<Result> Handle(RespondToInvitationCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
            return Result.Failure(Error.Unauthorized("Cần đăng nhập."));

        // Chỉ cho phép Accept hoặc Declined
        if (command.Response != InvitationStatus.Accepted && command.Response != InvitationStatus.Declined)
            return Result.Failure(new Error("JockeyInvitation.InvalidResponse", "Phản hồi không hợp lệ. Chỉ chấp nhận Accepted hoặc Declined."));

        // Lấy jockey profile của người dùng hiện tại
        var jockey = await jockeys.GetByUserIdAsync(userId, cancellationToken);
        if (jockey is null)
            return Result.Failure(JockeyErrors.NotFoundForCurrentUser);

        var invitation = await invitations.GetByIdAsync(command.InvitationId, cancellationToken);
        if (invitation is null)
            return Result.Failure(new Error("JockeyInvitation.NotFound", $"Không tìm thấy lời mời '{command.InvitationId}'."));

        if (invitation.JockeyId != jockey.Id)
            return Result.Failure(new Error("JockeyInvitation.Forbidden", "Lời mời này không dành cho bạn."));

        if (invitation.Status != InvitationStatus.Pending)
            return Result.Failure(new Error("JockeyInvitation.WrongStatus", "Lời mời không ở trạng thái Pending."));

        invitation.Respond(command.Response);

        // Nếu jockey chấp nhận, cập nhật race entry với jockeyId
        if (command.Response == InvitationStatus.Accepted)
        {
            var entry = await entries.GetByRaceAndHorseAsync(invitation.RaceId, invitation.HorseId, cancellationToken);
            if (entry is not null)
                entry.AssignJockey(jockey.Id);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
