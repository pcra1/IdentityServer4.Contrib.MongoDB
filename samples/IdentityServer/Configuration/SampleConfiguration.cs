using Open.IdentityServer;
using Open.IdentityServer.Models;

namespace IdentityServer.Configuration;

/// <summary>The clients and resources that are saved to MongoDB when it is empty.</summary>
public static class SampleConfiguration
{
    public const string ApiScopeName = "sample-api.read";

    public static IReadOnlyList<IdentityResource> IdentityResources { get; } =
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
        new IdentityResources.Email(),
    ];

    public static IReadOnlyList<ApiScope> ApiScopes { get; } =
    [
        new ApiScope(ApiScopeName, "Read from the sample API"),
    ];

    // The resource name becomes the audience of the access tokens, which the API checks.
    public static IReadOnlyList<ApiResource> ApiResources { get; } =
    [
        new ApiResource("sample-api", "Sample API") { Scopes = { ApiScopeName } },
    ];

    public static IReadOnlyList<Client> Clients =>
        [.. RecommendedClients, .. TokenExchangeClients.All, .. LegacyClients.All];

    private static IReadOnlyList<Client> RecommendedClients { get; } =
    [
        new Client
        {
            ClientId = "web-app",
            ClientName = "C# web app",
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedGrantTypes = GrantTypes.Code,
            RequirePkce = true,

            // Always show the consent page. Without this, a request with prompt=consent can skip it
            // when the user has to log in first (Open.IdentityServer 3.1.6).
            RequireConsent = true,

            RedirectUris = { "https://localhost:5002/signin-oidc" },
            PostLogoutRedirectUris = { "https://localhost:5002/signout-callback-oidc" },

            // Signs the user out of this app when they sign out of another one. The browser only sends the app's
            // cookie because everything is on localhost. Use BackChannelLogoutUri for an app on another domain.
            FrontChannelLogoutUri = "https://localhost:5002/signout-oidc",

            AllowedScopes = { "openid", "profile", "email", ApiScopeName },

            // ReUse is the default in Open.IdentityServer. It suits a client that can keep a secret,
            // because a stolen refresh token is no use without it.
            AllowOfflineAccess = true,
            RefreshTokenUsage = TokenUsage.ReUse,
        },
        new Client
        {
            ClientId = "browser-app",
            ClientName = "React browser app",
            RequireClientSecret = false, // a browser can't keep a secret, so PKCE protects the code instead
            AllowedGrantTypes = GrantTypes.Code,
            RequirePkce = true,

            RedirectUris = { "http://localhost:5173/callback" },
            PostLogoutRedirectUris = { "http://localhost:5173/" },
            AllowedScopes = { "openid", "profile", "email", ApiScopeName },

            // The package reads the allowed CORS origins from the clients in MongoDB.
            AllowedCorsOrigins = { "http://localhost:5173" },

            // A stolen refresh token works without a secret here, so replace it on each use and keep its lifetime short.
            AllowOfflineAccess = true,
            RefreshTokenUsage = TokenUsage.OneTimeOnly,
            AbsoluteRefreshTokenLifetime = 8 * 60 * 60, // seconds; the default is 30 days
        },
    ];
}
