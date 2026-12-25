using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Open.IdentityServer;
using Open.IdentityServer.Test;

namespace ExternalProvider.Pages.Account;

public sealed class LoginModel(TestUserStore users) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        TestUser user = users.FindByUsername("carol");
        await HttpContext.SignInAsync(new IdentityServerUser(user.SubjectId) { DisplayName = user.Username });
        return Redirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "~/Account/Login");
    }
}
