using Microsoft.AspNetCore.Mvc;

namespace construction_app_api.Middleware;

/// <summary>
/// Attribute to specify required roles for endpoint authorization
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequiredRolesAttribute : Attribute
{
    public string[] Roles { get; }

    public RequiredRolesAttribute(params string[] roles)
    {
        Roles = roles;
    }
}
