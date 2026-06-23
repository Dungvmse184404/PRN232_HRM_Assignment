using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Domain.Horses;

namespace HRM.Assignment.Horse.Application.Features.Horses.DeleteHorse;

/// <summary>Soft-deletes an owned horse; Racing cascades via Kafka (FR-07, ADR-0004).</summary>
public sealed record DeleteHorseCommand(Guid HorseId) : ICommand;

internal sealed class DeleteHorseHandler(
    IHorseRepository horses,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteHorseCommand>
{
    public async Task<Result> Handle(DeleteHorseCommand command, CancellationToken cancellationToken)
    {
        var loaded = await HorseAccess.LoadOwnedAsync(horses, currentUser, command.HorseId, cancellationToken);
        if (loaded.IsFailure)
            return Result.Failure(loaded.Error);

        loaded.Value.SoftDelete();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
