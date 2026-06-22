namespace HRM.Assignment.Identity.Application.Common.Abstractions;

/// <summary>Hashes and verifies passwords (BCrypt in Infrastructure).</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
