using Open.IdentityServer.Models;
using Open.IdentityServer.MongoDB.Interfaces;
using Open.IdentityServer.MongoDB.Mappers;

namespace IdentityServer.Configuration;

/// <summary>
/// Adds the sample clients and resources to an empty database. After that, MongoDB is the only source: changes to
/// <see cref="SampleConfiguration"/> have no effect until you drop the database, and what you delete stays deleted.
/// Start a single instance the first time, because this doesn't stop two from adding everything twice.
/// </summary>
public sealed class ConfigurationSeeder(IConfigurationDbContext context, ILogger<ConfigurationSeeder> logger)
{
    public async Task SeedAsync()
    {
        if (context.Clients.Any() || context.IdentityResources.Any() || context.ApiResources.Any() || context.ApiScopes.Any())
        {
            logger.LogInformation(
                "MongoDB already has clients or resources, so none were added. Drop the database to start again");
            return;
        }

        foreach (IdentityResource resource in SampleConfiguration.IdentityResources)
        {
            await context.AddIdentityResource(resource.ToEntity());
        }

        foreach (ApiScope scope in SampleConfiguration.ApiScopes)
        {
            await context.AddApiScope(scope.ToEntity());
        }

        foreach (ApiResource resource in SampleConfiguration.ApiResources)
        {
            await context.AddApiResource(resource.ToEntity());
        }

        foreach (Client client in SampleConfiguration.Clients)
        {
            await context.AddClient(client.ToEntity());
        }

        logger.LogInformation("Added the sample clients and resources to MongoDB");
    }
}
