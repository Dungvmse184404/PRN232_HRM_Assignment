using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Application.Common;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.Identity.Domain.Users;

namespace HRM.Assignment.Identity.Application.Features.Auth.RefreshToken;

internal sealed class RefreshTokenCommandHandler(
    IUserRepository users,
    IJwtTokenGenerator tokenGenerator,
    IUnitOfWork unitOfWork) : ICommandHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByRefreshTokenAsync(command.RefreshToken, cancellationToken);
        if (user is null || user.IsLocked)
            return Result.Failure<AuthResponse>(UserErrors.InvalidRefreshToken);

        var current = user.RefreshTokens.FirstOrDefault(t => t.Token == command.RefreshToken);
        if (current is null || !current.IsActive)
            return Result.Failure<AuthResponse>(UserErrors.InvalidRefreshToken);

        // Rotate: revoke the used token and issue a new pair.
        user.RevokeRefreshToken(current);
        var accessToken = tokenGenerator.GenerateAccessToken(user);
        var newRefreshToken = tokenGenerator.GenerateRefreshToken();
        user.IssueRefreshToken(newRefreshToken, DateTime.UtcNow.Add(tokenGenerator.RefreshTokenLifetime));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Roles.ToNames(),
            accessToken.Value,
            accessToken.ExpiresAtUtc,
            newRefreshToken);
    }
}
