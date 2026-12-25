using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;

namespace IdentityServer.Pages.Grants;

[Authorize]
public sealed class IndexModel(IIdentityServerInteractionService interaction) : PageModel
{
    public IReadOnlyList<Grant> Grants { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Grants = [.. await interaction.GetAllUserGrantsAsync()];
    }

    public async Task<IActionResult> OnPostRevokeAsync(string clientId)
    {
        await interaction.RevokeUserConsentAsync(clientId);
        return RedirectToPage();
    }
}
