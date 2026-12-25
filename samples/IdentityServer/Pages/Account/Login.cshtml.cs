using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;
using Open.IdentityServer.Test;

namespace IdentityServer.Pages.Account;

[AllowAnonymous]
public sealed class LoginModel(
    IIdentityServerInteractionService interaction,
    IAuthenticationSchemeProvider schemes,
    TestUserStore users) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string? ClientName { get; private set; }

    public IReadOnlyList<AuthenticationScheme> ExternalProviders { get; private set; } = [];

    public async Task OnGetAsync()
    {
        AuthorizationRequest? request = await GetAuthorizationRequestAsync();
        Input.Username = request?.LoginHint ?? string.Empty;
        await PreparePageAsync(request);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            if (users.ValidateCredentials(Input.Username, Input.Password))
            {
                TestUser user = users.FindByUsername(Input.Username);
                await HttpContext.SignInAsync(new IdentityServerUser(user.SubjectId) { DisplayName = user.Username });
                return RedirectToReturnUrl();
            }

            ModelState.AddModelError(string.Empty, "The username or password is wrong.");
        }

        await PreparePageAsync(await GetAuthorizationRequestAsync());
        return Page();
    }

    public async Task<IActionResult> OnPostCancelAsync()
    {
        AuthorizationRequest? request = await GetAuthorizationRequestAsync();
        if (request is null)
        {
            return RedirectToPage("/Index");
        }

        // Tells the client that the user refused, instead of leaving it waiting.
        await interaction.DenyAuthorizationAsync(request, AuthorizationError.AccessDenied);
        return RedirectToReturnUrl();
    }

    // Url.IsLocalUrl stops a crafted link from sending the user to another site after they sign in or cancel.
    // Don't rely on GetAuthorizationContextAsync for this: CVE-2024-39694 got past it in IdentityServer4.
    private RedirectResult RedirectToReturnUrl() =>
        Redirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "~/");

    private async Task<AuthorizationRequest?> GetAuthorizationRequestAsync() =>
        Url.IsLocalUrl(ReturnUrl) ? await interaction.GetAuthorizationContextAsync(ReturnUrl) : null;

    private async Task PreparePageAsync(AuthorizationRequest? request)
    {
        ClientName = request?.Client.ClientName ?? request?.Client.ClientId;
        ExternalProviders = [.. (await schemes.GetAllSchemesAsync()).Where(scheme => scheme.DisplayName is not null)];
    }

    public sealed class LoginInput
    {
        [Required(ErrorMessage = "Enter your username.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your password.")]
        public string Password { get; set; } = string.Empty;
    }
}
