using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace WebApp.Services;

/// <summary>Keeps track of which OpenID Connect registration signed the user in.</summary>
public static class OidcSchemes
{
    public const string Hybrid = "hybrid";
    public const string PropertyName = "oidc-scheme";

    public static string GetScheme(AuthenticationProperties? session) =>
        session?.GetString(PropertyName) ?? OpenIdConnectDefaults.AuthenticationScheme;
}
