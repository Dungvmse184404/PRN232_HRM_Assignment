using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.ConfirmJockeyEntry;

internal sealed class ConfirmJockeyEntryHandler(
    IJockeyInvitationRepository invitations,
    IRaceEntryRepository entries,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<ConfirmJockeyEntryCommand>
{
    public async Task<Result> Handle(ConfirmJockeyEntryCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerUserId)
            return Result.Failure(Error.Unauthorized("Cần đăng nhập."));

        var invitation = await invitations.GetByIdAsync(command.InvitationId, cancellationToken);
        if (invitation is null)
            return Result.Failure(new Error("JockeyInvitation.NotFound", $"Không tìm thấy lời mời '{command.InvitationId}'."));

        if (invitation.OwnerUserId != ownerUserId)
            return Result.Failure(new Error("JockeyInvitation.Forbidden", "Bạn không có quyền xác nhận lời mời này."));

        if (invitation.Status != InvitationStatus.Accepted)
            return Result.Failure(new Error("JockeyInvitation.WrongStatus", "Jockey chưa chấp nhận lời mời. Chỉ có thể xác nhận sau khi jockey Accept."));

        // Lấy race entry, đảm bảo chưa có jockey được xác nhận
        var entry = await entries.GetByRaceAndHorseAsync(invitation.RaceId, invitation.HorseId, cancellationToken);
        if (entry is null)
            return Result.Failure(RaceEntryErrors.NotFound(invitation.HorseId));

        if (entry.Status == EntryStatus.Confirmed && entry.JockeyId.HasValue && entry.JockeyId != invitation.JockeyId)
            return Result.Failure(RaceEntryErrors.JockeyAlreadyAssigned);

        // Xác nhận: đánh dấu invitation là Confirmed, gán jockey vào entry, confirm entry
        invitation.Respond(InvitationStatus.Confirmed);
        entry.AssignJockey(invitation.JockeyId);
        entry.Confirm();

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
