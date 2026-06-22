using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Domain.Users;

namespace HRM.Assignment.Identity.Application.Features.Users.LockUser;

/// <summary>Locks an account so it can no longer sign in (FR-04).</summary>
public sealed record LockUserCommand(Guid UserId) : ICommand;

internal sealed class LockUserCommandHandler(IUserRepository users, IUnitOfWork unitOfWork)
    : ICommandHandler<LockUserCommand>
{
    public async Task<Result> Handle(LockUserCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken);
        if (user is null)
            return Result.Failure(UserErrors.NotFound(command.UserId));

        user.Lock();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
