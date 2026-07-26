using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Results.ConfirmRaceResult;

internal sealed class ConfirmRaceResultHandler(
    IResultRepository results,
    IOfficiatingRepository officiating,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<ConfirmRaceResultCommand>
{
    public async Task<Result> Handle(ConfirmRaceResultCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } refereeId) 
            return Result.Failure(Error.Unauthorized("Chưa đăng nhập."));
            
        var result = await results.GetRaceResultAsync(command.RaceResultId, cancellationToken);
        if (result is null) 
            return Result.Failure(new Error("RaceResult.NotFound", "Kết quả không tồn tại."));
        
        if (result.Status != ResultStatus.Pending)
            return Result.Failure(new Error("RaceResult.NotPending", "Chỉ có thể xác nhận kết quả Pending."));

        // Admin can thiệp mọi cuộc đua không cần được mời; referee thì chỉ cuộc đua được phân công.
        if (!currentUser.IsInRole("Admin") &&
            !await officiating.ExistsAssignmentAsync(result.RaceId, refereeId, cancellationToken))
            return Result.Failure(new Error("Referee.NotAssigned", "Bạn không được phân công cho cuộc đua này."));

        result.Confirm(refereeId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();
    }
}
