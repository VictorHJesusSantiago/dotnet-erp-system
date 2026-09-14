using System.Security.Claims;

namespace ERP.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal principal)
    {
        return principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    }

    public static string GetEmail(this ClaimsPrincipal principal)
    {
        return principal.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
    }

    public static string GetFirstName(this ClaimsPrincipal principal)
    {
        return principal.FindFirst(ClaimTypes.GivenName)?.Value ?? string.Empty;
    }

    public static string GetLastName(this ClaimsPrincipal principal)
    {
        return principal.FindFirst(ClaimTypes.Surname)?.Value ?? string.Empty;
    }

    public static string GetFullName(this ClaimsPrincipal principal)
    {
        var firstName = principal.GetFirstName();
        var lastName = principal.GetLastName();
        return $"{firstName} {lastName}".Trim();
    }

    public static IEnumerable<string> GetRoles(this ClaimsPrincipal principal)
    {
        return principal.FindAll(ClaimTypes.Role).Select(c => c.Value);
    }

    public static bool HasRole(this ClaimsPrincipal principal, string role)
    {
        return principal.IsInRole(role);
    }

    public static bool HasAnyRole(this ClaimsPrincipal principal, params string[] roles)
    {
        return roles.Any(role => principal.IsInRole(role));
    }

    public static string GetTenantId(this ClaimsPrincipal principal)
    {
        return principal.FindFirst("TenantId")?.Value ?? string.Empty;
    }

    public static string GetPermission(this ClaimsPrincipal principal)
    {
        return principal.FindFirst("Permissions")?.Value ?? string.Empty;
    }

    public static bool HasPermission(this ClaimsPrincipal principal, string permission)
    {
        var permissions = principal.GetPermission().Split(',');
        return permissions.Contains(permission);
    }
}
