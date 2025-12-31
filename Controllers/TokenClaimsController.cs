using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AuthenMultiTenant.Services;

namespace AuthenMultiTenant.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TokenClaimsController : ControllerBase
{
    private readonly ITenantService _tenantService;
    private readonly ILogger<TokenClaimsController> _logger;

    public TokenClaimsController(ITenantService tenantService, ILogger<TokenClaimsController> logger)
    {
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <summary>
    /// Lấy tất cả claims từ token sau khi đăng nhập thành công
    /// </summary>
    [HttpGet("claims")]
    public IActionResult GetClaims()
    {
        try
        {
            var user = HttpContext.User;
            
            if (user?.Identity?.IsAuthenticated != true)
            {
                return Unauthorized(new { message = "User chưa đăng nhập" });
            }

            // Lấy tất cả claims
            var claims = user.Claims.Select(c => new
            {
                Type = c.Type,
                Value = c.Value,
                ValueType = c.ValueType,
                Issuer = c.Issuer
            }).ToList();

            // Lấy tenant ID
            var tenantId = _tenantService.GetTenantIdFromClaims(user);

            // Lấy tokens từ cookie/context nếu có
            var accessToken = HttpContext.GetTokenAsync("access_token").Result;
            var idToken = HttpContext.GetTokenAsync("id_token").Result;
            var refreshToken = HttpContext.GetTokenAsync("refresh_token").Result;

            var result = new
            {
                IsAuthenticated = user.Identity.IsAuthenticated,
                AuthenticationType = user.Identity.AuthenticationType,
                TenantId = tenantId,
                Claims = claims,
                Tokens = new
                {
                    HasAccessToken = !string.IsNullOrEmpty(accessToken),
                    HasIdToken = !string.IsNullOrEmpty(idToken),
                    HasRefreshToken = !string.IsNullOrEmpty(refreshToken)
                },
                UserInfo = new
                {
                    Name = user.FindFirst(ClaimTypes.Name)?.Value ?? user.FindFirst("name")?.Value,
                    Email = user.FindFirst(ClaimTypes.Email)?.Value ?? user.FindFirst("email")?.Value,
                    Subject = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst("sub")?.Value,
                    Roles = user.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role").Select(c => c.Value).ToList()
                }
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi lấy claims từ token");
            return StatusCode(500, new { message = "Lỗi khi xử lý yêu cầu", error = ex.Message });
        }
    }

    /// <summary>
    /// Lấy claim cụ thể theo type
    /// </summary>
    [HttpGet("claims/{claimType}")]
    public IActionResult GetClaimByType(string claimType)
    {
        try
        {
            var user = HttpContext.User;
            
            if (user?.Identity?.IsAuthenticated != true)
            {
                return Unauthorized(new { message = "User chưa đăng nhập" });
            }

            var claims = user.Claims
                .Where(c => c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase))
                .Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value,
                    ValueType = c.ValueType,
                    Issuer = c.Issuer
                })
                .ToList();

            if (!claims.Any())
            {
                return NotFound(new { message = $"Không tìm thấy claim với type: {claimType}" });
            }

            return Ok(claims);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi lấy claim theo type: {ClaimType}", claimType);
            return StatusCode(500, new { message = "Lỗi khi xử lý yêu cầu", error = ex.Message });
        }
    }

    /// <summary>
    /// Lấy thông tin tenant từ token
    /// </summary>
    [HttpGet("tenant")]
    public IActionResult GetTenantInfo()
    {
        try
        {
            var user = HttpContext.User;
            
            if (user?.Identity?.IsAuthenticated != true)
            {
                return Unauthorized(new { message = "User chưa đăng nhập" });
            }

            var tenantId = _tenantService.GetTenantIdFromClaims(user);

            if (string.IsNullOrEmpty(tenantId))
            {
                return NotFound(new { message = "Không tìm thấy thông tin tenant trong token" });
            }

            // Lấy các claims liên quan đến tenant
            var tenantClaims = user.Claims
                .Where(c => c.Type.Contains("tenant", StringComparison.OrdinalIgnoreCase) 
                         || c.Type.Contains("tid", StringComparison.OrdinalIgnoreCase))
                .Select(c => new
                {
                    Type = c.Type,
                    Value = c.Value
                })
                .ToList();

            var result = new
            {
                TenantId = tenantId,
                TenantClaims = tenantClaims,
                UserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst("sub")?.Value,
                UserEmail = user.FindFirst(ClaimTypes.Email)?.Value ?? user.FindFirst("email")?.Value
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi lấy thông tin tenant");
            return StatusCode(500, new { message = "Lỗi khi xử lý yêu cầu", error = ex.Message });
        }
    }

    /// <summary>
    /// Lấy raw token strings (nếu có)
    /// </summary>
    [HttpGet("tokens")]
    public async Task<IActionResult> GetTokens()
    {
        try
        {
            var user = HttpContext.User;
            
            if (user?.Identity?.IsAuthenticated != true)
            {
                return Unauthorized(new { message = "User chưa đăng nhập" });
            }

            var accessToken = await HttpContext.GetTokenAsync("access_token");
            var idToken = await HttpContext.GetTokenAsync("id_token");
            var refreshToken = await HttpContext.GetTokenAsync("refresh_token");

            var result = new
            {
                AccessToken = accessToken,
                IdToken = idToken,
                RefreshToken = refreshToken,
                TokenType = await HttpContext.GetTokenAsync("token_type"),
                ExpiresAt = await HttpContext.GetTokenAsync("expires_at")
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi lấy tokens");
            return StatusCode(500, new { message = "Lỗi khi xử lý yêu cầu", error = ex.Message });
        }
    }
}
