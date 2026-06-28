using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Officiating;

namespace HRM.Assignment.Racing.Application.Features.Officiating.CreateInspection;

internal sealed class CreateInspectionHandler(
    IOfficiatingRepository officiating,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateInspectionCommand>
{
    public async Task<Result> Handle(CreateInspectionCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } refereeId) 
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));

        var raceId = await officiating.GetRaceIdByEntryAsync(command.RaceEntryId, cancellationToken);
        if (raceId == Guid.Empty)
            return Result.Failure(new Error("Entry.NotFound", "Không tìm thấy Entry."));

        if (!await officiating.ExistsAssignmentAsync(raceId, refereeId, cancellationToken))
            return Result.Failure(new Error("Referee.NotAssigned", "Bạn không được phân công cho cuộc đua này."));

        var inspection = HorseInspection.Create(command.RaceEntryId, refereeId, command.Result, command.Note);
        officiating.AddInspection(inspection);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();
    }
}
