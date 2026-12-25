# Breaking Changes 

## **v5.0.0**

- The package now targets .NET 10 and .NET 11. .NET Core 3.1 is no longer supported.
- IdentityServer4 is replaced by [Open.IdentityServer](https://github.com/RockSolidKnowledge/Open.IdentityServer), a maintained Apache 2.0 fork. See the steps below.
- `MongoDB.Driver` moved from 2.x to 3.x, which needs a MongoDB server 4.4 or later. If your own code also uses the driver, see its [upgrade guide](https://www.mongodb.com/docs/drivers/csharp/current/reference/upgrade/).
- AutoMapper is no longer used. The public `*MapperProfile` classes are gone; the `ToModel()`, `ToEntity()` and `UpdateEntity()` extension methods are unchanged.

Existing MongoDB documents still load, so no data migration is needed.

### Moving from IdentityServer4 to Open.IdentityServer

1. Replace the `IdentityServer4.Contrib.MongoDB` package with `Open.IdentityServer.Contrib.MongoDB`, and any other `IdentityServer4` packages with their `Open.IdentityServer` versions.
2. Replace the `IdentityServer4` namespace with `Open.IdentityServer` throughout your code, for example `IdentityServer4.MongoDB` with `Open.IdentityServer.MongoDB`.
3. Replace `using IdentityModel;` with `using Open.IdentityServer;` where you use `JwtClaimTypes` or `OidcConstants`.

The Open.IdentityServer [migration guide](https://docs.identityserver.com/openidentityserver/migrating/from_ids4) has more detail. Skip its database steps, which are for SQL databases.

### Behaviour to check

- **TLS now follows the connection string.** Earlier versions ignored `tls=true` and `mongodb+srv://`, and connected without encryption unless `SslSettings` was set. If your connection string asks for TLS, your MongoDB server must support it and have a certificate that your application trusts.
- **Refresh tokens are reusable by default.** `Client.RefreshTokenUsage` now defaults to `ReUse`; in IdentityServer4 it was `OneTimeOnly`. Clients already stored in MongoDB keep their value. To keep single-use tokens for new clients, set `RefreshTokenUsage = TokenUsage.OneTimeOnly`.
- **Simultaneous use of a one-time refresh token now fails.** Only one of the requests succeeds, and the others get `invalid_grant`. Earlier versions could accept several. If a client can refresh from several places at once, such as browser tabs, let only one of them refresh, or accept recently used tokens by overriding `AcceptConsumedTokenAsync` in `DefaultRefreshTokenService`.
- **`IPersistedGrantDbContext` has two new methods**, `TryRemove` and `TryReplace`, which you need to add if you implement it yourself.
- **`prompt=consent` can be skipped.** In Open.IdentityServer 3.1.6, if a request has `prompt=consent` and the user has to log in first, the consent page is not shown afterwards. Clients with `RequireConsent = true` always show it.
- **Grants stored before this version have no session id**, so ending a session does not remove them. They stay valid until they expire or are revoked.
- **Pushed authorization requests and device codes are kept in memory**, not in MongoDB. If you run several instances, register your own `IPushedAuthorizationRequestStore` and `IDeviceFlowStore`.

## **v4.0.0**

As of IdentityServer v4.0.0 API scopes in the API resource model are now stored as strings. So, it will require a data schema update.

The *Scopes* property of *APIResource* object must change:

From:

```
Scopes =
{
    new Scope()
    {
        Name = "api2.full_access",
        DisplayName = "Full access to API 2"
    },
    new Scope
    {
        Name = "api2.read_only",
        DisplayName = "Read only access to API 2"
    }
}
```

To:

```
Scopes =
{
    "api2.full_access",
    "api2.read_only"
}
```

*ApiScope* objects are stored in an exclusive colletion inside *ConfigurationDbContext*.