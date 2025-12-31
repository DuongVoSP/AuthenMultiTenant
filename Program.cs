using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using AuthenMultiTenant.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Cấu hình Multi-Tenant với SSO (OpenID Connect)
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.Cookie.Name = "MultiTenantAuth";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
})
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    var authConfig = builder.Configuration.GetSection("Authentication");
    
    options.Authority = authConfig["Authority"];
    options.ClientId = authConfig["ClientId"];
    
    // Chỉ set ClientSecret nếu có giá trị (cho confidential client)
    // Nếu client là public, để trống hoặc xóa khỏi appsettings.json
    var clientSecret = authConfig["ClientSecret"];
    if (!string.IsNullOrWhiteSpace(clientSecret))
    {
        options.ClientSecret = clientSecret;
    }
    
    options.ResponseType = OpenIdConnectResponseType.Code;
    options.CallbackPath = authConfig["CallbackPath"];
    options.SignedOutCallbackPath = authConfig["SignedOutCallbackPath"];
    
    // Scopes
    var scopes = authConfig["Scope"]?.Split(' ') ?? new[] { "openid", "profile", "email" };
    foreach (var scope in scopes)
    {
        options.Scope.Add(scope);
    }
    
    // Lưu tokens
    options.SaveTokens = true;
    
    // Tắt PKCE nếu app là SPA type (không khuyến nghị, nên đổi app registration sang "Web")
    // Nếu app là "Web" application trong Azure AD, có thể bật lại UsePkce = true
    options.UsePkce = false;
    
    // Xử lý events để hỗ trợ multi-tenant
    options.Events = new OpenIdConnectEvents
    {
        OnTokenValidated = async context =>
        {
            // Lấy tenant từ claims (Azure AD thường có claim "tid" cho tenant ID)
            var tenantId = context.Principal?.FindFirst("tenant_id")?.Value 
                        ?? context.Principal?.FindFirst("tid")?.Value
                        ?? context.Principal?.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value;
            
            // Nếu không tìm thấy trong claims, thử lấy từ token response
            if (string.IsNullOrEmpty(tenantId) && context.TokenEndpointResponse != null)
            {
                tenantId = context.TokenEndpointResponse.GetParameter("tenant_id");
            }
            
            if (!string.IsNullOrEmpty(tenantId))
            {
                // Thêm tenant claim vào principal nếu chưa có
                var claimsIdentity = context.Principal?.Identity as System.Security.Claims.ClaimsIdentity;
                if (claimsIdentity != null && !claimsIdentity.HasClaim("tenant_id", tenantId))
                {
                    claimsIdentity.AddClaim(new System.Security.Claims.Claim("tenant_id", tenantId));
                }
            }
            
            await Task.CompletedTask;
        },
        OnUserInformationReceived = async context =>
        {
            // Xử lý thông tin user sau khi nhận được từ Identity Provider
            await Task.CompletedTask;
        }
    };
    
    // Map claims từ token
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        NameClaimType = "name",
        RoleClaimType = "role"
    };
    
    // Đọc claims từ token
    options.GetClaimsFromUserInfoEndpoint = true;
});

// Đăng ký các services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantService, TenantService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
