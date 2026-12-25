using Open.IdentityServer.Models;

namespace IdentityServer.Configuration;

/// <summary>
/// Clients for flows that you may still need for existing apps. Use the authorization code flow with PKCE for new ones,
/// as the clients in <see cref="SampleConfiguration"/> do.
/// </summary>
public static class LegacyClients
{
    public static IReadOnlyList<Client> All =>
    [
        // Hybrid: the browser carries an ID token along with the code. The ID token contains a hash of the code,
        // which protects the code instead of PKCE.
        new Client
        {
            ClientId = "web-app-hybrid",
            ClientName = "C# web app (hybrid flow)",
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedGrantTypes = GrantTypes.Hybrid,
            RequirePkce = false, // ASP.NET Core only sends PKCE parameters with the plain code flow
            RedirectUris = { "https://localhost:5002/signin-oidc-hybrid" },
            PostLogoutRedirectUris = { "https://localhost:5002/signout-callback-oidc-hybrid" },
            FrontChannelLogoutUri = "https://localhost:5002/signout-oidc-hybrid",
            AllowedScopes = { "openid", "profile", "email", SampleConfiguration.ApiScopeName },
            AllowOfflineAccess = true,
            RefreshTokenUsage = TokenUsage.ReUse,
        },

        // Implicit: the access token itself is in the redirect URL, where scripts, extensions and the browser history
        // can see it. The short lifetime and the single scope limit the damage.
        new Client
        {
            ClientId = "browser-app-implicit",
            ClientName = "React browser app (implicit flow)",
            AllowedGrantTypes = GrantTypes.Implicit,
            AllowAccessTokensViaBrowser = true,
            RequireClientSecret = false,
            RequireConsent = true, // stored in MongoDB when the user chooses to be remembered
            RedirectUris = { "http://localhost:5173/legacy-implicit.html" },
            AllowedScopes = { SampleConfiguration.ApiScopeName },
            AccessTokenLifetime = 300, // seconds
        },
    ];
}
