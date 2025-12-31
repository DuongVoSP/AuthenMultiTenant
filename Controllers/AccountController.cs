using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace AuthenMultiTenant.Controllers;

public class AccountController : Controller
{
    /// <summary>
    /// Trang login - redirect đến Identity Provider
    /// </summary>
    public IActionResult Login(string? returnUrl = null)
    {
        var redirectUrl = returnUrl ?? Url.Action("Index", "Home") ?? "/";
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(properties);
    }

    /// <summary>
    /// Logout
    /// </summary>
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return SignOut(new AuthenticationProperties
        {
            RedirectUri = Url.Action("Index", "Home") ?? "/"
        });
    }

    /// <summary>
    /// Access denied page
    /// </summary>
    public IActionResult AccessDenied()
    {
        return View();
    }
}
