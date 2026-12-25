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
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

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

        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);

        try
        {
            OpenIdConnectConfiguration configuration =
                await options.ConfigurationManager!.GetConfigurationAsync(timeout.Token);
            using HttpResponseMessage response =
                await options.Backchannel.PostAsync(configuration.RevocationEndpoint, form, timeout.Token);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // Don't keep the user signed in because the identity server is slow or unreachable.
            logger.LogWarning(exception, "The refresh token was not revoked");
        }
    }
}
