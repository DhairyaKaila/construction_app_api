using System.Security.Claims;

namespace construction_app_api.Middleware;

/// <summary>
/// Role-based authorization middleware
/// </summary>
public class RoleAuthorizationMiddleware
{
    private readonly RequestDelegate _next;

    public RoleAuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint != null)
        {
            // Check for RequiredRoles in metadata
            var requiredRolesMetadata = endpoint.Metadata.GetMetadata<RequiredRolesAttribute>();
            if (requiredRolesMetadata != null && requiredRolesMetadata.Roles.Length > 0)
            {
                var userRole = context.User.FindFirst(ClaimTypes.Role)?.Value;
                if (userRole == null || !requiredRolesMetadata.Roles.Contains(userRole))
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Forbidden: You don't have permission to access this resource");
                    return;
                }
            }
        }

        await _next(context);
    }
}
