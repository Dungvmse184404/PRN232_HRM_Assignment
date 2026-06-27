using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Entries;
using HRM.Assignment.Racing.Domain.Enums;
using HRM.Assignment.Racing.Domain.Races;

namespace HRM.Assignment.Racing.Application.Features.RaceEntries.RegisterHorse;

internal sealed class RegisterHorseHandler(
    IRaceRepository races,
    IRaceEntryRepository entries,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<RegisterHorseCommand, RaceEntryDto>
{
    public async Task<Result<RaceEntryDto>> Handle(RegisterHorseCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } ownerUserId)
            return Result.Failure<RaceEntryDto>(Error.Unauthorized("Cần đăng nhập để đăng ký ngựa."));

        var race = await races.GetByIdAsync(command.RaceId, cancellationToken);
        if (race is null)
            return Result.Failure<RaceEntryDto>(RaceErrors.NotFound(command.RaceId));

        if (race.Status != RaceStatus.RegistrationOpen && race.Status != RaceStatus.Scheduled)
            return Result.Failure<RaceEntryDto>(RaceErrors.NotScheduled);

        if (race.RegistrationDeadline.HasValue && DateTime.UtcNow > race.RegistrationDeadline.Value)
            return Result.Failure<RaceEntryDto>(RaceErrors.RegistrationClosed);

        if (await entries.ExistsAsync(command.RaceId, command.HorseId, cancellationToken))
            return Result.Failure<RaceEntryDto>(RaceEntryErrors.AlreadyRegistered);

        var entry = RaceEntry.Register(command.RaceId, command.HorseId, ownerUserId);

        entries.Add(entry);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return RaceEntryDto.FromEntry(entry, race.Name);
    }
}
