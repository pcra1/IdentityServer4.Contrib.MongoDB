using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Services;

namespace WebApp.Pages;

/// <summary>Starts a sign-in with the hybrid flow. See the "hybrid" registration in Program.cs.</summary>
public sealed class LegacyHybridModel : PageModel
{
    public IActionResult OnGet() =>
        Challenge(new AuthenticationProperties { RedirectUri = "/Session" }, OidcSchemes.Hybrid);
}
