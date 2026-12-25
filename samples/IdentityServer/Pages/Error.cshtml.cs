using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;

namespace IdentityServer.Pages;

[AllowAnonymous]
public sealed class ErrorModel(IIdentityServerInteractionService interaction) : PageModel
{
    public ErrorMessage? Message { get; private set; }

    public async Task OnGetAsync(string? errorId)
    {
        Message = await interaction.GetErrorContextAsync(errorId);
    }
}
