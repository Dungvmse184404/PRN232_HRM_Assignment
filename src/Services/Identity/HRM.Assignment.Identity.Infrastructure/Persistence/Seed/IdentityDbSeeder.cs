using HRM.Assignment.Identity.Application.Common.Abstractions;
using HRM.Assignment.Identity.Domain.Users;
using HRM.Assignment.Identity.Domain.Users.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HRM.Assignment.Identity.Infrastructure.Persistence.Seed;

/// <summary>
/// Applies pending migrations and seeds a default Admin account, since
/// Admin/RaceReferee cannot self-register (FR-05). Runs at startup.
/// </summary>
public static class IdentityDbSeeder
{
    public const string DefaultAdminEmail = "admin@hrm.local";
    public const string DefaultAdminPassword = "Admin@123";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var context = sp.GetRequiredService<IdentityDbContext>();
        var hasher = sp.GetRequiredService<IPasswordHasher>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityDbSeeder");

        await context.Database.MigrateAsync(cancellationToken);

        if (await context.Users.AnyAsync(u => u.Email == DefaultAdminEmail, cancellationToken))
            return;

        var admin = User.Register(
            DefaultAdminEmail,
            hasher.Hash(DefaultAdminPassword),
            "System Administrator",
            phone: null,
            roles: Role.Admin);

        context.Users.Add(admin);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded default admin account '{Email}'.", DefaultAdminEmail);
    }
}
