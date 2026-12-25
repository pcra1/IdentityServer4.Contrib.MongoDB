// Stands in for a provider such as Google or Microsoft Entra ID, so the external login works without registering
// an app with one. It keeps everything in memory, and it isn't part of what you would deploy.
using System.Security.Claims;
using Open.IdentityServer;
using Open.IdentityServer.Models;
using Open.IdentityServer.Test;

const string CookieScheme = "external-provider";

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException("This provider signs anyone in. Only run it in Development.");
}

TestUser carol = new()
{
    SubjectId = "carol-1234",
    Username = "carol",
    Claims =
    {
        new Claim(JwtClaimTypes.Name, "Carol Jones"),
        new Claim(JwtClaimTypes.Email, "carol@example.com"),
    },
};

Client identityServer = new()
{
    ClientId = "sample-identity-server",
    ClientSecrets = { new Secret("external-secret".Sha256()) },
    AllowedGrantTypes = GrantTypes.Code,
    RedirectUris = { "https://localhost:5001/signin-external" },
    PostLogoutRedirectUris = { "https://localhost:5001/signout-callback-external" },
    AllowedScopes = { "openid", "profile", "email" },
};

builder.Services.AddRazorPages();

builder.Services
    .AddIdentityServer(options =>
    {
        options.Authentication.CookieAuthenticationScheme = CookieScheme;
        options.Authentication.CheckSessionCookieName = "external-provider.session";
    })
    .AddInMemoryClients([identityServer])
    .AddInMemoryIdentityResources(
        [new IdentityResources.OpenId(), new IdentityResources.Profile(), new IdentityResources.Email()])
    .AddTestUsers([carol])
    .AddDeveloperSigningCredential();

// Cookies are shared between ports on localhost, so these need other names than the sample identity server's.
// This comes after AddIdentityServer, which would otherwise make its own cookie the default.
builder.Services.AddAuthentication(CookieScheme).AddCookie(CookieScheme, options =>
{
    options.Cookie.Name = CookieScheme;
    options.LoginPath = "/Account/Login";
});

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();
app.UseIdentityServer();
app.UseAuthorization();
app.MapRazorPages();

await app.RunAsync();
