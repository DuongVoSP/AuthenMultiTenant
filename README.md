# Multi-Tenant SSO Authentication - .NET Core 8

Dự án này cung cấp một ứng dụng web .NET Core 8 với hỗ trợ Single Sign-On (SSO) cho nhiều tenant khác nhau.

## Tính năng

- ✅ SSO authentication với OpenID Connect
- ✅ Hỗ trợ Multi-Tenant
- ✅ Controller API để đọc claims từ token sau khi đăng nhập
- ✅ Cookie-based session management
- ✅ Token validation và claims extraction

## Cấu hình

1. **Cập nhật appsettings.json** với thông tin Identity Provider của bạn:

```json
{
  "Authentication": {
    "Authority": "https://your-identity-provider.com",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
    "ResponseType": "code",
    "Scope": "openid profile email",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  }
}
```

2. **Các thông tin cần cấu hình:**
   - `Authority`: URL của Identity Provider (ví dụ: Azure AD, IdentityServer, Keycloak)
   - `ClientId`: Client ID được đăng ký tại Identity Provider
   - `ClientSecret`: Client Secret (nếu có)
   - `CallbackPath`: Đường dẫn callback sau khi đăng nhập thành công
   - `SignedOutCallbackPath`: Đường dẫn callback sau khi đăng xuất

## API Endpoints

### TokenClaimsController

#### GET /api/TokenClaims/claims
Lấy tất cả claims từ token sau khi đăng nhập thành công.

**Response:**
```json
{
  "isAuthenticated": true,
  "authenticationType": "Cookies",
  "tenantId": "tenant-123",
  "claims": [...],
  "tokens": {
    "hasAccessToken": true,
    "hasIdToken": true,
    "hasRefreshToken": false
  },
  "userInfo": {
    "name": "User Name",
    "email": "user@example.com",
    "subject": "sub-claim-value",
    "roles": ["role1", "role2"]
  }
}
```

#### GET /api/TokenClaims/claims/{claimType}
Lấy claims cụ thể theo type (ví dụ: `email`, `name`, `tenant_id`).

#### GET /api/TokenClaims/tenant
Lấy thông tin tenant từ token.

#### GET /api/TokenClaims/tokens
Lấy raw token strings (access_token, id_token, refresh_token).

## Cách sử dụng

1. **Restore packages:**
```bash
dotnet restore
```

2. **Chạy ứng dụng:**
```bash
dotnet run
```

3. **Truy cập:**
   - Trang chủ: `https://localhost:5001`
   - API claims: `https://localhost:5001/api/TokenClaims/claims` (cần đăng nhập trước)

## Multi-Tenant Support

Hệ thống hỗ trợ multi-tenant bằng cách:
- Tự động phát hiện tenant ID từ claims trong token
- Hỗ trợ nhiều format claim names: `tenant_id`, `tid`, `tenant`
- TenantService để truy xuất tenant ID từ bất kỳ đâu trong ứng dụng

## Notes

- Tất cả các API endpoints yêu cầu authentication (`[Authorize]`)
- Tokens được lưu trong authentication cookie
- Claims được extract từ ID token và UserInfo endpoint
