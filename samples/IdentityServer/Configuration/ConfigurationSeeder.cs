using Open.IdentityServer.Models;
using Open.IdentityServer.MongoDB.Interfaces;
using Open.IdentityServer.MongoDB.Mappers;

namespace IdentityServer.Configuration;

/// <summary>
/// Adds the sample clients and resources that are not in MongoDB yet. Existing documents are left alone,
/// so drop the database after changing <see cref="SampleConfiguration"/>.
/// </summary>
public sealed class ConfigurationSeeder(IConfigurationDbContext context, ILogger<ConfigurationSeeder> logger)
{
    public async Task SeedAsync()
    {
        foreach (IdentityResource resource in SampleConfiguration.IdentityResources)
        {
            if (!context.IdentityResources.Any(existing => existing.Name == resource.Name))
            {
                await context.AddIdentityResource(resource.ToEntity());
                logger.LogInformation("Added identity resource {Name}", resource.Name);
            }
        }

        foreach (ApiScope scope in SampleConfiguration.ApiScopes)
        {
            if (!context.ApiScopes.Any(existing => existing.Name == scope.Name))
            {
                await context.AddApiScope(scope.ToEntity());
                logger.LogInformation("Added API scope {Name}", scope.Name);
            }
        }

        foreach (ApiResource resource in SampleConfiguration.ApiResources)
        {
            if (!context.ApiResources.Any(existing => existing.Name == resource.Name))
            {
                await context.AddApiResource(resource.ToEntity());
                logger.LogInformation("Added API resource {Name}", resource.Name);
            }
        }

        foreach (Client client in SampleConfiguration.Clients)
        {
            if (!context.Clients.Any(existing => existing.ClientId == client.ClientId))
            {
                await context.AddClient(client.ToEntity());
                logger.LogInformation("Added client {ClientId}", client.ClientId);
            }
        }
    }
}
