using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Tournaments;
using HRM.Assignment.Racing.Domain.Enums;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.UpdateTournament;

internal sealed class UpdateTournamentHandler(
    ITournamentRepository tournaments,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateTournamentCommand, TournamentDto>
{
    public async Task<Result<TournamentDto>> Handle(UpdateTournamentCommand command, CancellationToken cancellationToken)
    {
        var tournament = await tournaments.GetByIdAsync(command.TournamentId, cancellationToken);
        if (tournament is null)
            return Result.Failure<TournamentDto>(TournamentErrors.NotFound(command.TournamentId));

        // M3 fix: chặn sửa giải khi đã Ongoing/Finished/Cancelled (giống UpdateRaceHandler).
        // Trước đây cho phép sửa mọi trạng thái -> thay đổi tên/ngày/thưởng sau khi giải đã kết thúc.
        if (tournament.Status is TournamentStatus.Ongoing or TournamentStatus.Finished or TournamentStatus.Cancelled)
            return Result.Failure<TournamentDto>(TournamentErrors.AlreadyStarted);

        tournament.UpdateDetails(
            command.Name.Trim(),
            string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
            string.IsNullOrWhiteSpace(command.Location) ? null : command.Location.Trim(),
            command.StartDate,
            command.EndDate);

        tournament.SetPrizePool(command.TotalPrizePool);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TournamentDto.FromTournament(tournament);
    }
}
