using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Services;

namespace WebApp.Pages;

[Authorize]
public sealed class SessionModel(
    ApiClient api,
    TokenRefresher tokenRefresher,
    TokenRevoker tokenRevoker,
    TokenExchanger tokenExchanger) : PageModel
{
    public Caller? Caller { get; private set; }

    public string? ExpiresAt { get; private set; }

    public Caller? ReportJobCaller { get; private set; }

    public bool ExchangeFailed { get; private set; }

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

    /// <summary>Gets a token for the report job with the custom grant type, and calls the API with it.</summary>
    public async Task<IActionResult> OnPostExchangeAsync(CancellationToken cancellationToken)
    {
        string? reportJobToken = await tokenExchanger.ExchangeAsync(cancellationToken);
        ReportJobCaller = reportJobToken is null ? null : await api.GetCallerAsync(cancellationToken, reportJobToken);
        ExchangeFailed = ReportJobCaller is null;

        await OnGetAsync(cancellationToken);
        return Page();
    }

    // Signs out of this app and of the identity server.
    public async Task<IActionResult> OnPostSignOutAsync(CancellationToken cancellationToken)
    {
        await tokenRevoker.RevokeAsync(cancellationToken);
        AuthenticateResult session = await HttpContext.AuthenticateAsync();
        return SignOut(
            new AuthenticationProperties { RedirectUri = "/" },
            CookieAuthenticationDefaults.AuthenticationScheme,
            OidcSchemes.GetScheme(session.Properties));
    }
}
