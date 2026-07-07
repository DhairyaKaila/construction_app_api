using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace construction_app_api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static bool TryGetUserId(this ClaimsPrincipal principal, out int userId)
    {
        userId = 0;

        if (principal?.Identity is not { IsAuthenticated: true })
        {
            return false;
        }

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)
            ?? principal.FindFirst("userId")
            ?? principal.FindFirst("UserID")
            ?? principal.FindFirst(JwtRegisteredClaimNames.Sub);

        return userIdClaim != null && int.TryParse(userIdClaim.Value, out userId);
    }
}
