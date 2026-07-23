using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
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

        if (command.Response == InvitationStatus.Declined)
        {
            invitation.Respond(InvitationStatus.Declined);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        // Jockey Accept = xác nhận luôn tham gia cuộc đua (bỏ bước Horse Owner phải xác nhận thêm lần nữa
        // - jockey đã đồng ý là đủ). Đi thẳng invitation -> Confirmed và entry -> Confirmed.
        var entry = await entries.GetByRaceAndHorseAsync(invitation.RaceId, invitation.HorseId, cancellationToken);
        if (entry is null)
            return Result.Failure(RaceEntryErrors.NotFound(invitation.HorseId));

        // Phòng trường hợp ngựa đã có jockey khác được xác nhận trước đó (2 lời mời cùng chấp nhận).
        if (entry.Status == EntryStatus.Confirmed && entry.JockeyId.HasValue && entry.JockeyId != jockey.Id)
            return Result.Failure(RaceEntryErrors.JockeyAlreadyAssigned);

        invitation.Respond(InvitationStatus.Confirmed);
        entry.AssignJockey(jockey.Id);
        entry.Confirm();

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
