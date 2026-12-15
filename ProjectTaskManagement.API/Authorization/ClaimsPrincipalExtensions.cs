using System.Security.Claims;
using ProjectTaskManagement.Core.Enums;

namespace ProjectTaskManagement.API.Authorization;

public static class ClaimsPrincipalExtensions
{
    public static bool TryGetUserId(this ClaimsPrincipal user, out int userId)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }

    public static bool TryGetUserRole(this ClaimsPrincipal user, out UserRole role)
    {
        var value = user.FindFirstValue(ClaimTypes.Role);
        return Enum.TryParse(value, ignoreCase: false, out role);
    }
}
