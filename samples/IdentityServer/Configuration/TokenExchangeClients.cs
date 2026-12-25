using IdentityServer.Grants;
using Open.IdentityServer.Models;

namespace IdentityServer.Configuration;

/// <summary>A client for the custom grant type in <see cref="TokenExchangeGrantValidator"/>.</summary>
public static class TokenExchangeClients
{
    public static IReadOnlyList<Client> All =>
    [
        new Client
        {
            ClientId = "report-job",
            ClientName = "Background report job",
            ClientSecrets = { new Secret("report-secret".Sha256()) },
            AllowedGrantTypes = { TokenExchangeGrantValidator.TokenExchange },
            AllowedScopes = { SampleConfiguration.ApiScopeName },
            AccessTokenLifetime = 300, // seconds: just enough for the job
        },
    ];
}
