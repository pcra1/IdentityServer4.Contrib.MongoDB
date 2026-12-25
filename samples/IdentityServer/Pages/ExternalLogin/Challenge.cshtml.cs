using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IdentityServer.Pages.ExternalLogin;

/// <summary>Sends the user to an external provider.</summary>
[AllowAnonymous]
public sealed class ChallengeModel(IAuthenticationSchemeProvider schemes) : PageModel
{
    public async Task<IActionResult> OnGetAsync(string scheme, string? returnUrl)
    {
        // Only the providers that the login page offers, not internal schemes such as cookies.
        AuthenticationScheme? provider = await schemes.GetSchemeAsync(scheme);
        if (provider?.DisplayName is null)
        {
            return NotFound();
        }

        AuthenticationProperties properties = new()
        {
            RedirectUri = Url.Page("Callback"),
            Items =
            {
                [CallbackModel.ProviderKey] = provider.Name,
                [CallbackModel.ReturnUrlKey] = Url.IsLocalUrl(returnUrl) ? returnUrl : "~/",
            },
        };
        return Challenge(properties, provider.Name);
    }
}
