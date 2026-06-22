using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Domain.Users;

namespace HRM.Assignment.Identity.Application.Features.Users.UnlockUser;

/// <summary>Unlocks a previously locked account (FR-04).</summary>
public sealed record UnlockUserCommand(Guid UserId) : ICommand;

internal sealed class UnlockUserCommandHandler(IUserRepository users, IUnitOfWork unitOfWork)
    : ICommandHandler<UnlockUserCommand>
{
    public async Task<Result> Handle(UnlockUserCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken);
        if (user is null)
            return Result.Failure(UserErrors.NotFound(command.UserId));

        user.Unlock();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
