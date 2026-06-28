using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Officiating;

namespace HRM.Assignment.Racing.Application.Features.Officiating.AssignReferee;

internal sealed class AssignRefereeHandler(
    IOfficiatingRepository officiating,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<AssignRefereeCommand>
{
    public async Task<Result> Handle(AssignRefereeCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } adminId) 
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));
            
        if (await officiating.ExistsAssignmentAsync(command.RaceId, command.RefereeUserId, cancellationToken))
            return Result.Failure(new Error("Referee.AlreadyAssigned", "Trọng tài đã được phân công."));

        var assignment = RefereeAssignment.Create(command.RaceId, command.RefereeUserId, adminId);
        officiating.AddAssignment(assignment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
