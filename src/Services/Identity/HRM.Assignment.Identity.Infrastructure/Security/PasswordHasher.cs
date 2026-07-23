using HRM.Assignment.Identity.Application.Common.Abstractions;

namespace HRM.Assignment.Identity.Infrastructure.Security;

/// <summary>BCrypt-backed password hasher (FR-01).</summary>
internal sealed class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string passwordHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Malformed/legacy hash - treat as a failed verification.
            return false;
        }
    }
}
