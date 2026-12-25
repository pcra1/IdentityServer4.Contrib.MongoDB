# Sample

An identity server that keeps its clients, resources and grants in MongoDB with [Open.IdentityServer.Contrib.MongoDB](https://www.nuget.org/packages/Open.IdentityServer.Contrib.MongoDB), and three apps that use it.

| Project | Address | What it does |
| --- | --- | --- |
| [`IdentityServer`](IdentityServer) | <https://localhost:5001> | Login, consent, logout and grants pages |
| [`WebApp`](WebApp) | <https://localhost:5002> | C# web app: signs in, calls the API, refreshes its token |
| [`Api`](Api) | <https://localhost:5003> | Accepts access tokens from the identity server |
| [`BrowserApp`](BrowserApp) | <http://localhost:5173> | React app: does the same from the browser |

## Run it

You need the [.NET SDK](https://dotnet.microsoft.com/download) 10 or later with the .NET 10 runtime, [Node.js](https://nodejs.org) 22.22, 24.15 or 26 and later, and Docker.

1. Trust the ASP.NET Core development certificate, if you haven't before. On Linux, also follow the instructions that this prints.

   ```bash
   dotnet dev-certs https --trust
   ```

2. In this folder, start MongoDB, or set `MongoDB:ConnectionString` in [`IdentityServer/appsettings.json`](IdentityServer/appsettings.json) to your own server, version 4.4 or later.

   ```bash
   docker compose up -d
   ```

3. Start each app in its own terminal.

   ```bash
   dotnet run --project IdentityServer
   dotnet run --project Api
   dotnet run --project WebApp
   cd BrowserApp && npm ci && npm run dev
   ```

4. Open <https://localhost:5002> or <http://localhost:5173>, and sign in as `alice` / `alice` or `bob` / `bob`.

## See what is in MongoDB

Open a shell on the sample's database:

```bash
docker compose exec mongodb mongosh IdentityServerSample
```

```js
db.Clients.find({}, { ClientId: 1, AllowedCorsOrigins: 1 })
db.PersistedGrants.find({}, { Type: 1, ClientId: 1, SubjectId: 1, Expiration: 1 })
```

After you sign in, `PersistedGrants` holds a `refresh_token` for each app. Now revoke an app on the [grants page](https://localhost:5001/Grants) and run the query again: its documents are gone, and **Refresh token** in that app fails. Access tokens that were already issued keep working until they expire, because the API checks them without asking the identity server.

## Where to look

- **Registering the stores:** [`IdentityServer/Program.cs`](IdentityServer/Program.cs).
- **Clients and resources:** [`SampleConfiguration.cs`](IdentityServer/Configuration/SampleConfiguration.cs) defines them, and [`ConfigurationSeeder.cs`](IdentityServer/Configuration/ConfigurationSeeder.cs) saves them when the database is empty. After that, MongoDB is the only source, so drop the database if you want to load your changes.
- **Refresh tokens:** new clients get reusable refresh tokens by default. The web app keeps that, because it has a secret. The browser app can't keep one, so it sets `RefreshTokenUsage = TokenUsage.OneTimeOnly`, which replaces the token on each use, and a shorter lifetime.
- **Signing out:** both apps revoke their refresh token, which would otherwise keep working. Signing out of the identity server also signs the user out of the web app, through its `FrontChannelLogoutUri`. That works because everything runs on localhost: browsers don't send the app's `SameSite=Lax` cookie from a page on another domain, so use `BackChannelLogoutUri` there. The browser app doesn't have one, so it stays signed in until its own **Sign out** is used or its refresh token expires.
- **Consent:** the web app's client sets `RequireConsent = true`. In Open.IdentityServer 3.1.6, `prompt=consent` alone doesn't show the consent page if the user has to log in first. The page can't remember the answer, because Open.IdentityServer always asks again when an app requests `offline_access`.
- **Return URLs:** the [login page](IdentityServer/Pages/Account/Login.cshtml.cs) checks them with `Url.IsLocalUrl` before every redirect. Do the same in your own pages, because login pages based on the IdentityServer4 quickstart can have the open redirect described in CVE-2024-39694.
- **CORS:** the identity server allows the origins in each client's `AllowedCorsOrigins`. The API has its own list in [`Api/appsettings.json`](Api/appsettings.json).

## Before you use it in production

- Replace the test users in `SampleUsers.cs` with a real user store. This package doesn't store users.
- Replace `AddDeveloperSigningCredential` with a signing key that you manage.
- Replace the web app's client secret, and keep it out of source control. The identity server uses the hash in the `Clients` collection, so changing only `SampleConfiguration.cs` leaves the old secret working.
- Connect to MongoDB with TLS, by adding `tls=true` to the connection string or using a `mongodb+srv://` address.
- If you run several instances, register your own `IDeviceFlowStore` and `IPushedAuthorizationRequestStore`. Device codes and pushed authorization requests are kept in memory otherwise.

## Test it

The tests in [`e2e`](e2e) start all four apps and drive them in Chromium. Stop the apps first, and leave MongoDB running. They use a separate database, `IdentityServerSampleE2E`.

```bash
cd e2e
npm ci
npx playwright install chromium
npm test
```

To run them against the package source in this repository instead of the NuGet version, set `USE_LOCAL_PACKAGE=true`. That needs the .NET 11 SDK. To run the identity server that way yourself, use `dotnet run --project IdentityServer -p:UseLocalPackage=true`.
