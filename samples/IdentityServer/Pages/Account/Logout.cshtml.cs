using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;

namespace IdentityServer.Pages.Account;

[AllowAnonymous]
public sealed class LogoutModel(IIdentityServerInteractionService interaction) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? LogoutId { get; set; }

    /// <summary>Calls the FrontChannelLogoutUri of each app that the user signed in to. Set once they are signed out.</summary>
    public string? SignOutIframeUrl { get; private set; }

    public string RedirectUri { get; private set; } = "/";

    public async Task<IActionResult> OnGetAsync()
    {
        LogoutRequest? request = await interaction.GetLogoutContextAsync(LogoutId);

        // The prompt stops other sites from signing the user out. It isn't needed when a client sent a valid request.
        bool showPrompt = User.Identity?.IsAuthenticated == true && request?.ShowSignoutPrompt != false;
        return showPrompt ? Page() : await SignOutAsync(request);
    }

    public async Task<IActionResult> OnPostAsync() =>
        await SignOutAsync(await interaction.GetLogoutContextAsync(LogoutId));

    private async Task<IActionResult> SignOutAsync(LogoutRequest? request)
    {
        string? provider = User.FindFirstValue(JwtClaimTypes.IdentityProvider);
        if (provider is not null && provider != IdentityServerConstants.LocalIdentityProvider)
        {
            // Keep the client's request, because the user comes back here after signing out of the provider.
            string? logoutId = LogoutId ?? await interaction.CreateLogoutContextAsync();
            await HttpContext.SignOutAsync();
            return SignOut(
                new AuthenticationProperties { RedirectUri = Url.Page("/Account/Logout", new { logoutId }) }, provider);
        }

        await HttpContext.SignOutAsync();

        // Open.IdentityServer has already checked this address against the client's PostLogoutRedirectUris.
        RedirectUri = request?.PostLogoutRedirectUri ?? "/";
        SignOutIframeUrl = request?.SignOutIFrameUrl;

        // The page has to load the frame before the user moves on.
        return SignOutIframeUrl is null ? Redirect(RedirectUri) : Page();
    }
}
