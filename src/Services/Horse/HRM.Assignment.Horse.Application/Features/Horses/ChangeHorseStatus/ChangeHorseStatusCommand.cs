using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Application.Common.Models;
using HRM.Assignment.Horse.Domain.Horses;
using HRM.Assignment.Horse.Domain.Horses.Enums;

namespace HRM.Assignment.Horse.Application.Features.Horses.ChangeHorseStatus;

/// <summary>Marks a horse Active/Retired (FR-07).</summary>
public sealed record ChangeHorseStatusCommand(Guid HorseId, HorseStatus Status) : ICommand<HorseDto>;

internal sealed class ChangeHorseStatusHandler(
    IHorseRepository horses,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<ChangeHorseStatusCommand, HorseDto>
{
    public async Task<Result<HorseDto>> Handle(ChangeHorseStatusCommand command, CancellationToken cancellationToken)
    {
        var loaded = await HorseAccess.LoadOwnedAsync(horses, currentUser, command.HorseId, cancellationToken);
        if (loaded.IsFailure)
            return Result.Failure<HorseDto>(loaded.Error);

        loaded.Value.ChangeStatus(command.Status);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return HorseDto.FromHorse(loaded.Value);
    }
}
