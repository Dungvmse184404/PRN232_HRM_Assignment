using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Racing.Application.Common.Abstractions;
using HRM.Assignment.Racing.Application.Common.Messaging;
using HRM.Assignment.Racing.Application.Common.Models;
using HRM.Assignment.Racing.Domain.Tournaments;

namespace HRM.Assignment.Racing.Application.Features.Tournaments.CreateTournament;

internal sealed class CreateTournamentHandler(
    ITournamentRepository tournaments,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateTournamentCommand, TournamentDto>
{
    public async Task<Result<TournamentDto>> Handle(CreateTournamentCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } adminId)
            return Result.Failure<TournamentDto>(Error.Unauthorized("Cần đăng nhập để tạo giải đấu."));

        var tournament = Tournament.Create(
            command.Name.Trim(),
            string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
            string.IsNullOrWhiteSpace(command.Location) ? null : command.Location.Trim(),
            command.StartDate,
            command.EndDate,
            command.MaxSlots,
            adminId);

        tournaments.Add(tournament);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TournamentDto.FromTournament(tournament);
    }
}
