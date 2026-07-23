using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Application.Common;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.Identity.Domain.Users;
using HRM.Assignment.Identity.Domain.Users.Enums;

namespace HRM.Assignment.Identity.Application.Features.Users.AssignRoles;

/// <summary>
/// Replaces a user's roles (FR-05). Admin-only - unlike self-registration
/// this may grant any role, including Admin and RaceReferee.
/// </summary>
public sealed record AssignRolesCommand(Guid UserId, IReadOnlyList<Role> Roles) : ICommand<UserDto>;

internal sealed class AssignRolesCommandHandler(IUserRepository users, IUnitOfWork unitOfWork)
    : ICommandHandler<AssignRolesCommand, UserDto>
{
    public async Task<Result<UserDto>> Handle(AssignRolesCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken);
        if (user is null)
            return Result.Failure<UserDto>(UserErrors.NotFound(command.UserId));

        user.AssignRoles(command.Roles.Combine());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return UserDto.FromUser(user);
    }
}
