# Breaking Changes 

## **v5.0.0**

- The package now targets .NET 10. .NET Core 3.1 is no longer supported.
- `MongoDB.Driver` moved from 2.x to 3.x, which needs a MongoDB server 4.4 or later. If your own code also uses the driver, see its [upgrade guide](https://www.mongodb.com/docs/drivers/csharp/current/reference/upgrade/). The stored documents keep the same format, so no data migration is needed.
- AutoMapper is no longer used. The public `*MapperProfile` classes are gone; the `ToModel()`, `ToEntity()` and `UpdateEntity()` extension methods are unchanged.

### Known vulnerability in IdentityServer4

IdentityServer4 is archived, and its last version (4.1.2) is affected by [CVE-2024-39694](https://github.com/advisories/GHSA-ff4q-64jc-gx98), an open redirect that will not be patched. Restoring this package therefore reports `NU1902`. In your login, consent and external login pages, check every return URL with `IUrlHelper.IsLocalUrl` before redirecting to it, and don't rely on `IsValidReturnUrl` or `GetAuthorizationContextAsync` for that. The `Host` sample shows how.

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