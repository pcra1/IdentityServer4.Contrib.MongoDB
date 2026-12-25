using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;

namespace ExternalProvider.Pages.Account;

public sealed class LogoutModel(IIdentityServerInteractionService interaction) : PageModel
{
    public async Task<IActionResult> OnGetAsync(string? logoutId)
    {
        LogoutRequest? request = await interaction.GetLogoutContextAsync(logoutId);
        if (request?.PostLogoutRedirectUri is not string redirectUri)
        {
            return RedirectToPage("Login"); // not a request from the sample identity server, so stay signed in
        }

        await HttpContext.SignOutAsync();
        return Redirect(redirectUri);
    }
}
