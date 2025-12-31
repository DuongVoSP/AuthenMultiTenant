namespace AuthenMultiTenant.Services;

public interface ITenantService
{
    string? GetCurrentTenantId();
    string? GetTenantIdFromClaims(System.Security.Claims.ClaimsPrincipal user);
}
