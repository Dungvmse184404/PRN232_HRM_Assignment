using HRM.Assignment.BuildingBlocks.Domain.Results;
using HRM.Assignment.Identity.Application.Common;
using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Application.Common.Messaging;
using HRM.Assignment.Identity.Application.Common.Models;
using HRM.Assignment.Identity.Domain.Users;

namespace HRM.Assignment.Identity.Application.Features.Auth.Login;

internal sealed class LoginCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator tokenGenerator,
    IUnitOfWork unitOfWork) : ICommandHandler<LoginCommand, AuthResponse>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var user = await users.GetByEmailAsync(email, cancellationToken);

        // Same error whether the account is missing or the password is wrong (FR-02 TC02).
        if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

        // Only after valid credentials do we disclose the locked state (FR-02 TC03).
        if (user.IsLocked)
            return Result.Failure<AuthResponse>(UserErrors.AccountLocked);

        var accessToken = tokenGenerator.GenerateAccessToken(user);
        var refreshToken = tokenGenerator.GenerateRefreshToken();
        user.IssueRefreshToken(refreshToken, DateTime.UtcNow.Add(tokenGenerator.RefreshTokenLifetime));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email,
            user.FullName,
            user.Roles.ToNames(),
            accessToken.Value,
            accessToken.ExpiresAtUtc,
            refreshToken);
    }
}
