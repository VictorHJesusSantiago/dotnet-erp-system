using System.Security.Claims;
using ERP.Application.Interfaces;
using ERP.Web.Extensions;

namespace ERP.Web.Helpers;

public class UserContextHelper : ICurrentUserProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContextHelper(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    public Guid GetCurrentUserId()
    {
        var userIdClaim = UserId;
        if (userIdClaim != null && Guid.TryParse(userIdClaim, out var userId))
            return userId;
        return Guid.Empty;
    }

    public string GetCurrentUserName()
    {
        return _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "system";
    }

    public string GetCurrentUserEmail()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
    }

    public IEnumerable<string> GetCurrentUserRoles()
    {
        return _httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();
    }

    public bool IsInRole(string role)
    {
        return _httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
    }

    public string GetClientIpAddress()
    {
        return _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "unknown";
    }

    public string GetUserAgent()
    {
        return _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString() ?? "unknown";
    }

    public string GetCorrelationId()
    {
        return _httpContextAccessor.HttpContext?.Request?.Headers["X-Correlation-ID"].ToString() ?? Guid.NewGuid().ToString();
    }
}
