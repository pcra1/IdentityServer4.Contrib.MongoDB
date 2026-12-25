using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace WebApp.Services;

/// <summary>
/// Swaps the signed-in user's access token for one that belongs to the report job, with the custom grant type in
/// IdentityServer/Grants/TokenExchangeGrantValidator.cs.
/// </summary>
public sealed class TokenExchanger(
    IHttpContextAccessor httpContextAccessor,
    IOptionsMonitor<OpenIdConnectOptions> optionsMonitor,
    IConfiguration appConfiguration)
{
    /// <returns>The report job's access token, or null when the identity server refuses the exchange.</returns>
    public async Task<string?> ExchangeAsync(CancellationToken cancellationToken)
    {
        string? accessToken = await httpContextAccessor.HttpContext!.GetTokenAsync("access_token");
        OpenIdConnectOptions options = optionsMonitor.Get(OpenIdConnectDefaults.AuthenticationScheme);
        OpenIdConnectConfiguration configuration =
            await options.ConfigurationManager!.GetConfigurationAsync(cancellationToken);

        using FormUrlEncodedContent form = new(new Dictionary<string, string>
        {
            ["grant_type"] = "urn:ietf:params:oauth:grant-type:token-exchange",
            ["subject_token"] = accessToken ?? string.Empty,
            ["subject_token_type"] = "urn:ietf:params:oauth:token-type:access_token",
            ["scope"] = "sample-api.read",
            ["client_id"] = appConfiguration["ReportJob:ClientId"]!,
            ["client_secret"] = appConfiguration["ReportJob:ClientSecret"]!,
        });
        using HttpResponseMessage response =
            await options.Backchannel.PostAsync(configuration.TokenEndpoint, form, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return new OpenIdConnectMessage(await response.Content.ReadAsStringAsync(cancellationToken)).AccessToken;
    }
}
