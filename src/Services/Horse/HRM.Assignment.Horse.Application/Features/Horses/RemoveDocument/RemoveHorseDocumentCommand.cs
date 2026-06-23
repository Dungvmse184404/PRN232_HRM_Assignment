using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Horse.Application.Common;
using HRM.Assignment.Horse.Application.Common.Abstractions;
using HRM.Assignment.Horse.Application.Common.Messaging;
using HRM.Assignment.Horse.Domain.Horses;

namespace HRM.Assignment.Horse.Application.Features.Horses.RemoveDocument;

/// <summary>Removes a document from a horse (FR-08).</summary>
public sealed record RemoveHorseDocumentCommand(Guid HorseId, Guid DocumentId) : ICommand;

internal sealed class RemoveHorseDocumentHandler(
    IHorseRepository horses,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<RemoveHorseDocumentCommand>
{
    public async Task<Result> Handle(RemoveHorseDocumentCommand command, CancellationToken cancellationToken)
    {
        var loaded = await HorseAccess.LoadOwnedAsync(horses, currentUser, command.HorseId, cancellationToken);
        if (loaded.IsFailure)
            return Result.Failure(loaded.Error);

        if (!loaded.Value.RemoveDocument(command.DocumentId))
            return Result.Failure(HorseErrors.DocumentNotFound);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
