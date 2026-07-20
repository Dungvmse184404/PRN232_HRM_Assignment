using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Domain.Users;

namespace HRM.Assignment.Identity.Application.Features.Users.DeleteUser;

/// <summary>Soft-deletes an account via <c>is_active=false</c> (FR-04, ADR-0004).</summary>
public sealed record DeleteUserCommand(Guid UserId) : ICommand;

internal sealed class DeleteUserCommandHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IHorseLookupClient horseLookup) : ICommandHandler<DeleteUserCommand>
{
    public async Task<Result> Handle(DeleteUserCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken);
        if (user is null)
            return Result.Failure(UserErrors.NotFound(command.UserId));

        // Synchronous guard via gRPC (needs an immediate, consistent answer — unlike the
        // eventual-consistency of RabbitMQ integration events). Fails open if Horse is
        // unreachable (see GrpcHorseLookupClient); a soft delete stays reversible either way.
        var activeHorseCount = await horseLookup.CountActiveHorsesByOwnerAsync(command.UserId, cancellationToken);
        if (activeHorseCount > 0)
            return Result.Failure(UserErrors.HasActiveHorses(activeHorseCount));

        user.SoftDelete();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
