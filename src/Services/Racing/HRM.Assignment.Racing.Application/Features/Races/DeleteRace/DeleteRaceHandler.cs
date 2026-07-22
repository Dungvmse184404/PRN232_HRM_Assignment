using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Races.DeleteRace;

internal sealed class DeleteRaceHandler(
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteRaceCommand>
{
    public async Task<Result> Handle(DeleteRaceCommand command, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(command.RaceId));

        // FR-09/10: chỉ cho xóa khi chưa bắt đầu (Scheduled) và chưa có ai đăng ký.
        if (race.Status != RaceStatus.Scheduled)
            return Result.Failure(RaceErrors.CannotDelete);

        var entryCount = await races.CountEntriesAsync(command.RaceId, cancellationToken);
        if (entryCount > 0)
            return Result.Failure(RaceErrors.CannotDelete);

        race.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
