using System.Security.Claims;
using HRM.Assignment.Prediction.Application.Common.Abstractions;

namespace HRM.Assignment.Prediction.API.Common;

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
