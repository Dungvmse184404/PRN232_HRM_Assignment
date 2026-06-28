using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Officiating;

namespace HRM.Assignment.Racing.Application.Features.Officiating.RecordViolation;

internal sealed class RecordViolationHandler(
    IOfficiatingRepository officiating,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<RecordViolationCommand>
{
    public async Task<Result> Handle(RecordViolationCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } refereeId) 
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));

        if (!await officiating.ExistsAssignmentAsync(command.RaceId, refereeId, cancellationToken))
            return Result.Failure(new Error("Referee.NotAssigned", "Bạn không được phân công cho cuộc đua này."));

        var violation = Violation.Record(command.RaceId, command.RaceEntryId, command.JockeyId, command.Type, command.Severity, command.Penalty, command.Note, refereeId);
        officiating.AddViolation(violation);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();
    }
}
