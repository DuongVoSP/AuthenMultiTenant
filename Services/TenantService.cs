using System.Security.Claims;

namespace AuthenMultiTenant.Services;

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? GetCurrentTenantId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return GetTenantIdFromClaims(user);
    }

    public string? GetTenantIdFromClaims(ClaimsPrincipal? user)
    {
        if (user == null) return null;

        // Thử nhiều cách để lấy tenant ID từ claims
        return user.FindFirst("tenant_id")?.Value
            ?? user.FindFirst("tid")?.Value
            ?? user.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value
            ?? user.FindFirst("tenant")?.Value;
    }
}
