using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Jockeys;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.Jockeys.SendInvitation;

internal sealed class SendInvitationHandler(
    IJockeyRepository jockeys,
    IJockeyInvitationRepository invitations,
    IRaceEntryRepository entries,
    IRaceRepository races,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<SendInvitationCommand, JockeyInvitationDto>
{
    public async Task<Result<JockeyInvitationDto>> Handle(SendInvitationCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerUserId)
            return Result.Failure<JockeyInvitationDto>(Error.Unauthorized("Cần đăng nhập."));

        // Validate race tồn tại
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<JockeyInvitationDto>(RaceErrors.NotFound(command.RaceId));

        // Validate race entry tồn tại và owner đúng
        var entry = await entries.GetByRaceAndHorseAsync(command.RaceId, command.HorseId, cancellationToken);
        if (entry is null)
            return Result.Failure<JockeyInvitationDto>(RaceEntryErrors.NotFound(command.HorseId));

        if (entry.OwnerUserId != ownerUserId)
            return Result.Failure<JockeyInvitationDto>(RaceEntryErrors.NotOwner);

        // Validate jockey tồn tại
        var jockey = await jockeys.GetByIdAsync(command.JockeyId, cancellationToken);
        if (jockey is null)
            return Result.Failure<JockeyInvitationDto>(JockeyErrors.NotFound(command.JockeyId));

        // Kiểm tra đã có invitation active chưa
        var existing = await invitations.GetActiveInvitationAsync(command.RaceId, command.HorseId, cancellationToken);
        if (existing is not null)
            return Result.Failure<JockeyInvitationDto>(new Error("JockeyInvitation.AlreadyExists", "Đã có lời mời đang chờ xử lý cho ngựa này trong cuộc đua."));

        var invitation = JockeyInvitation.Send(command.RaceId, command.HorseId, ownerUserId, command.JockeyId, command.Message);
        invitations.Add(invitation);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return JockeyInvitationDto.From(invitation, race.Name, jockey.FullName);
    }
}
