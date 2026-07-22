using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.Races.RemoveRaceRound;

internal sealed class RemoveRaceRoundHandler(
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<RemoveRaceRoundCommand, RaceDto>
{
    public async Task<Result<RaceDto>> Handle(RemoveRaceRoundCommand command, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<RaceDto>(RaceErrors.NotFound(command.RaceId));

        if (race.Status is RaceStatus.Ongoing or RaceStatus.Finished or RaceStatus.Cancelled)
            return Result.Failure<RaceDto>(RaceErrors.InvalidStatusForEdit);

        if (!race.RemoveRound(command.RoundId))
            return Result.Failure<RaceDto>(RaceErrors.RoundNotFound(command.RoundId));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await CreateRaceHandler.MapToDto(races, race.Id, cancellationToken);
    }
}
