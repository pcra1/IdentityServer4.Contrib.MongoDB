using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer;
using Open.IdentityServer.Test;

namespace IdentityServer.Pages.ExternalLogin;

/// <summary>Turns the identity from an external provider into a local user and signs that user in.</summary>
[AllowAnonymous]
public sealed class CallbackModel(TestUserStore users) : PageModel
{
    public const string ProviderKey = "provider";
    public const string ReturnUrlKey = "returnUrl";

    public async Task<IActionResult> OnGetAsync()
    {
        AuthenticateResult external =
            await HttpContext.AuthenticateAsync(IdentityServerConstants.ExternalCookieAuthenticationScheme);
        if (!external.Succeeded)
        {
            return RedirectToPage("/Account/Login", new { externalLoginFailed = true });
        }

        string provider = external.Properties.Items[ProviderKey]!;
        string externalId = external.Principal.FindFirstValue(JwtClaimTypes.Subject)
            ?? external.Principal.FindFirstValue(ClaimTypes.NameIdentifier) // AddGoogle and similar handlers use this
            ?? throw new InvalidOperationException($"{provider} did not send a user ID.");

        // Match on the provider and its user ID, never on the email address: a provider may not have verified it,
        // and then anyone could take over a local account. A real app would save the new user in its user store.
        TestUser user = users.FindByExternalProvider(provider, externalId)
            ?? users.AutoProvisionUser(provider, externalId, GetProfileClaims(external.Principal));

        IdentityServerUser localUser = new(user.SubjectId)
        {
            DisplayName = user.Username,
            IdentityProvider = provider,
        };

        // The logout page needs the provider's ID token to sign the user out there too.
        AuthenticationProperties properties = new();
        if (external.Properties.GetTokenValue("id_token") is string idToken)
        {
            properties.StoreTokens([new AuthenticationToken { Name = "id_token", Value = idToken }]);
        }

        await HttpContext.SignInAsync(localUser, properties);
        await HttpContext.SignOutAsync(IdentityServerConstants.ExternalCookieAuthenticationScheme);

        string? returnUrl = external.Properties.Items[ReturnUrlKey];
        return Redirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "~/");
    }

    private static List<Claim> GetProfileClaims(ClaimsPrincipal principal)
    {
        List<Claim> claims = [];
        if ((principal.FindFirstValue(JwtClaimTypes.Name) ?? principal.FindFirstValue(ClaimTypes.Name)) is string name)
        {
            claims.Add(new Claim(JwtClaimTypes.Name, name));
        }

        if ((principal.FindFirstValue(JwtClaimTypes.Email) ?? principal.FindFirstValue(ClaimTypes.Email)) is string email)
        {
            claims.Add(new Claim(JwtClaimTypes.Email, email));
        }

        return claims;
    }
}
