using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.Races.AddRaceRound;

internal sealed class AddRaceRoundHandler(
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<AddRaceRoundCommand, RaceDto>
{
    public async Task<Result<RaceDto>> Handle(AddRaceRoundCommand command, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<RaceDto>(RaceErrors.NotFound(command.RaceId));

        if (race.Status is RaceStatus.Ongoing or RaceStatus.Finished or RaceStatus.Cancelled)
            return Result.Failure<RaceDto>(RaceErrors.InvalidStatusForEdit);

        if (race.Rounds.Any(r => r.RoundNumber == command.RoundNumber))
            return Result.Failure<RaceDto>(RaceErrors.DuplicateRounds);

        race.AddRound(new RaceRound(
            Guid.NewGuid(), race.Id, command.RoundNumber,
            string.IsNullOrWhiteSpace(command.Name) ? null : command.Name.Trim(),
            command.ScheduledTime));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await CreateRaceHandler.MapToDto(races, race.Id, cancellationToken);
    }
}
