using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Application.Features.Races.CreateRace;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.Races.UpdateRaceRound;

internal sealed class UpdateRaceRoundHandler(
    IRaceRepository races,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateRaceRoundCommand, RaceDto>
{
    public async Task<Result<RaceDto>> Handle(UpdateRaceRoundCommand command, CancellationToken cancellationToken)
    {
        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<RaceDto>(RaceErrors.NotFound(command.RaceId));

        if (race.Status is RaceStatus.Ongoing or RaceStatus.Finished or RaceStatus.Cancelled)
            return Result.Failure<RaceDto>(RaceErrors.InvalidStatusForEdit);

        var round = race.Rounds.FirstOrDefault(r => r.Id == command.RoundId);
        if (round is null)
            return Result.Failure<RaceDto>(RaceErrors.RoundNotFound(command.RoundId));

        if (race.Rounds.Any(r => r.Id != command.RoundId && r.RoundNumber == command.RoundNumber))
            return Result.Failure<RaceDto>(RaceErrors.DuplicateRounds);

        round.UpdateDetails(
            command.RoundNumber,
            string.IsNullOrWhiteSpace(command.Name) ? null : command.Name.Trim(),
            command.ScheduledTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await CreateRaceHandler.MapToDto(races, race.Id, cancellationToken);
    }
}
