using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Tournaments;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.ChangeTournamentStatus;

internal sealed class ChangeTournamentStatusHandler(
    ITournamentRepository tournaments,
    IUnitOfWork unitOfWork) : ICommandHandler<ChangeTournamentStatusCommand>
{
    public async Task<Result> Handle(ChangeTournamentStatusCommand command, CancellationToken cancellationToken)
    {
        var tournament = await tournaments.GetByIdAsync(command.TournamentId, cancellationToken);
        if (tournament is null)
            return Result.Failure(TournamentErrors.NotFound(command.TournamentId));

        tournament.ChangeStatus(command.Status);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
