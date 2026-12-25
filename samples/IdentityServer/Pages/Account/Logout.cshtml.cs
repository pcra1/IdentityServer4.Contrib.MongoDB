using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;

namespace IdentityServer.Pages.Account;

[AllowAnonymous]
public sealed class LogoutModel(IIdentityServerInteractionService interaction) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? LogoutId { get; set; }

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
        await HttpContext.SignOutAsync();

        // Open.IdentityServer has already checked this address against the client's PostLogoutRedirectUris.
        return request?.PostLogoutRedirectUri is string redirectUri ? Redirect(redirectUri) : RedirectToPage("/Index");
    }
}
