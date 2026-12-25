using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;

namespace IdentityServer.Pages.Consent;

[Authorize]
public sealed class IndexModel(IIdentityServerInteractionService interaction) : PageModel
{
    private AuthorizationRequest _request = null!;

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    [BindProperty]
    public List<string> ConsentedScopes { get; set; } = [];

    [BindProperty]
    public bool RememberConsent { get; set; } = true;

    public string ClientName => _request.Client.ClientName ?? _request.Client.ClientId;

    /// <summary>Open.IdentityServer always asks again when an app wants offline access, whatever was remembered.</summary>
    public bool CanRememberConsent =>
        _request.Client.AllowRememberConsent && !_request.ValidatedResources.Resources.OfflineAccess;

    public IReadOnlyList<ScopeItem> Scopes { get; private set; } = [];

    /// <summary>Loads the authorization request before any handler, and rejects return URLs that are not local.</summary>
    public override async Task OnPageHandlerExecutionAsync(
        PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        AuthorizationRequest? request =
            Url.IsLocalUrl(ReturnUrl) ? await interaction.GetAuthorizationContextAsync(ReturnUrl) : null;

        if (request is null)
        {
            context.Result = RedirectToPage("/Error");
            return;
        }

        _request = request;
        await next();
    }

    public void OnGet()
    {
        Scopes = GetScopes(_ => true);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Scopes = GetScopes(ConsentedScopes.Contains);
        string[] consented = Scopes.Where(scope => scope.Checked).Select(scope => scope.Name).ToArray();

        await interaction.GrantConsentAsync(_request, new ConsentResponse
        {
            ScopesValuesConsented = consented,
            RememberConsent = CanRememberConsent && RememberConsent,
        });

        return LocalRedirect(ReturnUrl!);
    }

    public async Task<IActionResult> OnPostDenyAsync()
    {
        await interaction.DenyAuthorizationAsync(_request, AuthorizationError.AccessDenied);
        return LocalRedirect(ReturnUrl!);
    }

    private List<ScopeItem> GetScopes(Func<string, bool> isChecked)
    {
        Resources resources = _request.ValidatedResources.Resources;
        List<ScopeItem> scopes = [];

        foreach (Resource resource in resources.IdentityResources.Cast<Resource>().Concat(resources.ApiScopes))
        {
            bool required = resource is IdentityResource { Required: true } or ApiScope { Required: true };
            scopes.Add(new ScopeItem(
                resource.Name, resource.DisplayName ?? resource.Name, required, required || isChecked(resource.Name)));
        }

        if (resources.OfflineAccess)
        {
            string name = IdentityServerConstants.StandardScopes.OfflineAccess;
            scopes.Add(new ScopeItem(name, "Stay signed in when you are away", false, isChecked(name)));
        }

        return scopes;
    }
}
