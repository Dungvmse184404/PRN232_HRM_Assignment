using System.Security.Claims;
using HRM.Assignment.Horse.Application.Common.Abstractions;

namespace HRM.Assignment.Horse.API.Common;

/// <summary>
/// Reads the authenticated caller from the JWT on the current request.
/// JwtBearer maps the token's <c>sub</c> claim onto
/// <see cref="ClaimTypes.NameIdentifier"/>, and each role onto
/// <see cref="ClaimTypes.Role"/>.
/// </summary>
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public Guid? UserId =>
        Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? Principal?.FindFirstValue("sub"), out var id)
            ? id
            : null;

    public bool IsInRole(string role) => Principal?.IsInRole(role) ?? false;
}
