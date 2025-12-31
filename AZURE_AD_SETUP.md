# Hướng dẫn cấu hình Azure AD App Registration

## Vấn đề hiện tại

Lỗi `AADSTS9002327` xảy ra vì Azure AD app đang được đăng ký là **"Single-Page Application" (SPA)**, nhưng ứng dụng .NET Core MVC của bạn đang sử dụng **server-side authentication flow**.

SPA clients chỉ có thể sử dụng tokens qua cross-origin requests (từ browser JavaScript), không thể dùng server-side flow.

## Giải pháp: Thay đổi App Registration sang "Web"

### Bước 1: Truy cập Azure Portal
1. Đăng nhập vào [Azure Portal](https://portal.azure.com)
2. Vào **Azure Active Directory** > **App registrations**
3. Tìm và chọn app của bạn (Client ID: `f1516f4c-895e-4aa5-8b1b-bb0d7d3820b3`)

### Bước 2: Xóa SPA Platform
1. Vào **Authentication** trong menu bên trái
2. Tìm mục **Single-page application** trong **Platform configurations**
3. Click vào nó và chọn **Delete** để xóa platform này

### Bước 3: Thêm Web Platform
1. Trong trang **Authentication**, click **Add a platform**
2. Chọn **Web**
3. Thêm Redirect URI:
   - `https://localhost:5001/signin-oidc` (cho development)
   - `https://yourdomain.com/signin-oidc` (cho production)
4. Thêm Logout URL (nếu cần):
   - `https://localhost:5001/signout-callback-oidc`
5. Click **Configure**

### Bước 4: Tạo Client Secret (nếu cần)
1. Vào **Certificates & secrets** trong menu bên trái
2. Click **New client secret**
3. Nhập mô tả và chọn thời gian hết hạn
4. Click **Add**
5. **Lưu lại giá trị Secret** (chỉ hiển thị 1 lần)
6. Thêm vào `appsettings.json`:
```json
"ClientSecret": "your-secret-value-here"
```

### Bước 5: Cập nhật code
Sau khi đổi sang Web platform, bạn có thể:
- Bật lại PKCE nếu muốn (tùy chọn, nhưng khuyến nghị)
- Sử dụng Client Secret nếu đã tạo

Cập nhật `Program.cs`:
```csharp
options.UsePkce = true; // Có thể bật lại nếu muốn
```

## Lưu ý quan trọng

- **SPA Platform**: Chỉ dùng cho JavaScript apps chạy trong browser
- **Web Platform**: Dùng cho server-side apps như ASP.NET Core MVC
- Sau khi đổi sang Web, app sẽ hoạt động với server-side authentication flow

## Nếu không thể thay đổi App Registration

Nếu bạn không có quyền thay đổi app registration, bạn có thể:
1. Tạo app registration mới với type "Web"
2. Cập nhật ClientId và ClientSecret trong `appsettings.json`
3. Hoặc liên hệ admin Azure AD để thay đổi

## Kiểm tra sau khi cấu hình

Sau khi hoàn thành các bước trên:
1. Restart ứng dụng
2. Thử đăng nhập lại
3. Lỗi `AADSTS9002327` sẽ không còn xuất hiện
