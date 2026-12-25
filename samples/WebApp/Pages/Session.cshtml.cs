using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Services;

namespace WebApp.Pages;

[Authorize]
public sealed class SessionModel(
    ApiClient api, TokenRefresher tokenRefresher, TokenRevoker tokenRevoker) : PageModel
{
    public Caller? Caller { get; private set; }

    public string? ExpiresAt { get; private set; }

    [TempData]
    public string? RefreshResult { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Caller = await api.GetCallerAsync(cancellationToken);
        ExpiresAt = await HttpContext.GetTokenAsync("expires_at");
    }

    public async Task<IActionResult> OnPostRefreshAsync(CancellationToken cancellationToken)
    {
        RefreshResult = await tokenRefresher.RefreshAsync(cancellationToken) ?? "ok";
        return RedirectToPage();
    }

    // Signs out of this app and of the identity server.
    public async Task<IActionResult> OnPostSignOutAsync(CancellationToken cancellationToken)
    {
        await tokenRevoker.RevokeAsync(cancellationToken);
        return SignOut(
            new AuthenticationProperties { RedirectUri = "/" },
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }
}
