using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Domain.Tournaments;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.DeleteTournament;

internal sealed class DeleteTournamentHandler(
    ITournamentRepository tournaments,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteTournamentCommand>
{
    public async Task<Result> Handle(DeleteTournamentCommand command, CancellationToken cancellationToken)
    {
        var tournament = await tournaments.GetByIdAsync(command.TournamentId, cancellationToken);
        if (tournament is null)
            return Result.Failure(TournamentErrors.NotFound(command.TournamentId));

        // FR-09: chỉ cho xóa khi còn Draft.
        if (tournament.Status != TournamentStatus.Draft)
            return Result.Failure(TournamentErrors.CannotDelete);

        // Không xóa nếu đã có race thuộc giải (kể cả khi Draft).
        var raceCount = await tournaments.CountRacesAsync(command.TournamentId, cancellationToken);
        if (raceCount > 0)
            return Result.Failure(TournamentErrors.CannotDelete);

        tournament.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
