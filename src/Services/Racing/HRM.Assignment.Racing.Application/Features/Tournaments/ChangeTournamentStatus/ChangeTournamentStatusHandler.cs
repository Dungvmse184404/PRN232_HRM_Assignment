using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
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

        // C2 fix: validate transition qua domain guard (state machine).
        // Trước đây truyền thẳng status mới vào entity -> Admin có thể reset Finished -> Draft.
        if (!tournament.CanTransitionTo(command.Status))
            return Result.Failure(TournamentErrors.InvalidStatusTransition(tournament.Status, command.Status));

        tournament.ChangeStatus(command.Status);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
