using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Races;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Races.ChangeRaceStatus;

internal sealed class ChangeRaceStatusHandler(
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<ChangeRaceStatusCommand>
{
    public async Task<Result> Handle(ChangeRaceStatusCommand command, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(command.RaceId));

        race.ChangeStatus(command.Status);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
