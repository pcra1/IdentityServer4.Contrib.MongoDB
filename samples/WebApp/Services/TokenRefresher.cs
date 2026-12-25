using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace WebApp.Services;

/// <summary>Swaps the refresh token for a new access token and saves the result in the authentication cookie.</summary>
public sealed class TokenRefresher(
    IHttpContextAccessor httpContextAccessor,
    IOptionsMonitor<OpenIdConnectOptions> optionsMonitor)
{
    /// <returns>Null on success, otherwise the error from the identity server.</returns>
    public async Task<string?> RefreshAsync(CancellationToken cancellationToken)
    {
        HttpContext httpContext = httpContextAccessor.HttpContext!;
        AuthenticateResult session = await httpContext.AuthenticateAsync();
        string? refreshToken = session.Properties?.GetTokenValue("refresh_token");
        if (!session.Succeeded || refreshToken is null)
        {
            return "no_refresh_token";
        }

        OpenIdConnectOptions options = optionsMonitor.Get(OpenIdConnectDefaults.AuthenticationScheme);
        OpenIdConnectConfiguration configuration =
            await options.ConfigurationManager!.GetConfigurationAsync(cancellationToken);

        using FormUrlEncodedContent form = new(new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["refresh_token"] = refreshToken,
            ["client_id"] = options.ClientId!,
            ["client_secret"] = options.ClientSecret!,
        });
        using HttpResponseMessage response =
            await options.Backchannel.PostAsync(configuration.TokenEndpoint, form, cancellationToken);
        OpenIdConnectMessage tokens = new(await response.Content.ReadAsStringAsync(cancellationToken));
        if (!response.IsSuccessStatusCode)
        {
            return tokens.Error ?? response.StatusCode.ToString();
        }

        DateTimeOffset expiresAt =
            DateTimeOffset.UtcNow.AddSeconds(int.Parse(tokens.ExpiresIn, CultureInfo.InvariantCulture));
        session.Properties!.UpdateTokenValue("access_token", tokens.AccessToken);
        session.Properties.UpdateTokenValue("refresh_token", tokens.RefreshToken ?? refreshToken);
        session.Properties.UpdateTokenValue("expires_at", expiresAt.ToString("o", CultureInfo.InvariantCulture));
        await httpContext.SignInAsync(session.Principal, session.Properties);
        return null;
    }
}
