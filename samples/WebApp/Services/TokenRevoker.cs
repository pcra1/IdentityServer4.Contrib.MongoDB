using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace WebApp.Services;

/// <summary>Ends the refresh token, which would otherwise keep working after the user signs out.</summary>
public sealed class TokenRevoker(
    IHttpContextAccessor httpContextAccessor,
    IOptionsMonitor<OpenIdConnectOptions> optionsMonitor,
    ILogger<TokenRevoker> logger)
{
    public async Task RevokeAsync(CancellationToken cancellationToken)
    {
        AuthenticateResult session = await httpContextAccessor.HttpContext!.AuthenticateAsync();
        string? refreshToken = session.Properties?.GetTokenValue("refresh_token");
        if (refreshToken is null)
        {
            return;
        }

        OpenIdConnectOptions options = optionsMonitor.Get(OidcSchemes.GetScheme(session.Properties));
        using FormUrlEncodedContent form = new(new Dictionary<string, string>
        {
            ["token"] = refreshToken,
            ["token_type_hint"] = "refresh_token",
            ["client_id"] = options.ClientId!,
            ["client_secret"] = options.ClientSecret!,
        });

        try
        {
            OpenIdConnectConfiguration configuration =
                await options.ConfigurationManager!.GetConfigurationAsync(cancellationToken);
            using HttpResponseMessage response =
                await options.Backchannel.PostAsync(configuration.RevocationEndpoint, form, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException exception)
        {
            // Don't keep the user signed in because of this.
            logger.LogWarning(exception, "The refresh token was not revoked");
        }
    }
}
