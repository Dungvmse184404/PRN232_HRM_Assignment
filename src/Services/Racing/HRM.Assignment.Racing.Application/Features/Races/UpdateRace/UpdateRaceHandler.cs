using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.Races.UpdateRace;

internal sealed class UpdateRaceHandler(
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateRaceCommand>
{
    public async Task<Result> Handle(UpdateRaceCommand command, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure(RaceErrors.NotFound(command.RaceId));

        race.UpdateDetails(
            command.Name.Trim(),
            command.ScheduledStart,
            command.ScheduledEnd,
            command.DistanceM,
            command.MaxHorses,
            command.RegistrationDeadline);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
