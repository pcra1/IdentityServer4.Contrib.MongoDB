# Open.IdentityServer.Contrib.MongoDB

MongoDB persistence layer for [Open.IdentityServer](https://github.com/RockSolidKnowledge/Open.IdentityServer), the maintained open-source successor to IdentityServer4.

It stores:

- **Configuration data:** clients, identity resources, API resources and API scopes. Allowed CORS origins are read from the clients.
- **Operational data:** persisted grants, such as authorization codes, refresh tokens, reference tokens and user consents. Expired grants can be cleaned up in the background.

Device codes and pushed authorization requests are not stored in MongoDB. Open.IdentityServer keeps them in memory unless you register your own `IDeviceFlowStore` and `IPushedAuthorizationRequestStore`, which you need to do if you run several instances.

> **Upgrading from `IdentityServer4.Contrib.MongoDB`?** Package names, namespaces and some defaults have changed. Follow [UPDATE.md](UPDATE.md). Your existing MongoDB data still loads.

## Requirements

- .NET 10 or .NET 11
- MongoDB server 4.4 or later

## Installation

The package is not on NuGet yet. Until it is, build it from source with the .NET 11 SDK, which builds for both .NET versions:

```bash
git clone https://github.com/pcra1/Open.IdentityServer.Contrib.MongoDB.git
cd Open.IdentityServer.Contrib.MongoDB
dotnet pack src/Open.IdentityServer.MongoDB -c Release -o artifacts/packages
```

Then, in your own project's folder, add the package from the `artifacts/packages` folder:

```bash
dotnet nuget add source /path/to/Open.IdentityServer.Contrib.MongoDB/artifacts/packages --name local-identityserver
dotnet add package Open.IdentityServer.Contrib.MongoDB --prerelease
```

## Usage

Add the connection settings to `appsettings.json`:

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "Database": "IdentityServer"
  }
}
```

Register the stores in `Program.cs`:

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
IConfigurationSection mongoDb = builder.Configuration.GetSection("MongoDB");

builder.Services.AddIdentityServer()
    .AddConfigurationStore(mongoDb)
    .AddOperationalStore(mongoDb, cleanup =>
    {
        cleanup.Enable = true;     // off by default
        cleanup.Interval = 3600;   // seconds, 60 by default
    })
    .AddDeveloperSigningCredential(); // for development only

WebApplication app = builder.Build();

app.UseIdentityServer();
app.Run();
```

Both methods also accept an `Action<MongoDBConfiguration>` if you prefer to configure the connection in code.

### Connecting with TLS

TLS follows the connection string: it is used with a `tls=true` option or a `mongodb+srv://` address. Set `SslSettings` to customise the TLS connection, which also turns TLS on:

```csharp
builder.Services.AddIdentityServer()
    .AddConfigurationStore(options =>
    {
        options.ConnectionString = connectionString;
        options.Database = "IdentityServer";
        options.SslSettings = new MongoDB.Driver.SslSettings();
    });
```

Set it for `AddOperationalStore` in the same way.

### Adding clients and resources

Use `IConfigurationDbContext` with the `ToEntity()` extension methods, for example before `app.Run()`:

```csharp
using System.Linq;
using Open.IdentityServer.Models;
using Open.IdentityServer.MongoDB.Interfaces;
using Open.IdentityServer.MongoDB.Mappers;

using (IServiceScope scope = app.Services.CreateScope())
{
    IConfigurationDbContext context = scope.ServiceProvider.GetRequiredService<IConfigurationDbContext>();

    if (!context.Clients.Any())
    {
        ApiScope apiScope = new ApiScope("api1", "My API");
        Client client = new Client
        {
            ClientId = "client",
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedGrantTypes = GrantTypes.ClientCredentials,
            AllowedScopes = { "api1" }
        };

        await context.AddApiScope(apiScope.ToEntity());
        await context.AddClient(client.ToEntity());
    }
}
```

## Running the sample

[`src/Host`](src/Host) is a sample identity server with a login page. It needs MongoDB on `localhost:27017`, and adds sample clients, resources and scopes on first start. You can sign in with the test users in [`TestUsers.cs`](src/Host/Quickstart/TestUsers.cs).

```bash
docker run -d -p 27017:27017 mongo:8.0
dotnet run --project src/Host --framework net11.0
```

Then open <http://localhost:5000>.

## Building

```bash
./build.sh      # Linux and macOS
./build.ps1     # Windows
```

You need the .NET 11 SDK and the .NET 10 runtime. This builds the solution, runs the tests on both .NET versions and writes the package to `artifacts/packages`.

## License

[Apache 2.0](LICENSE)

This project is based on [IdentityServer4.Contrib.MongoDB](https://github.com/diogodamiani/IdentityServer4.Contrib.MongoDB) by Diogo Damiani, which follows the official IdentityServer4 [EntityFramework](https://github.com/IdentityServer/IdentityServer4.EntityFramework) persistence layer.
