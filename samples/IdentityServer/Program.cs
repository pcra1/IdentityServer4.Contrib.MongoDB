using IdentityServer.Configuration;
using IdentityServer.Grants;
using Open.IdentityServer;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException(
        "This sample uses test users and a developer signing key. Replace both before running it outside Development.");
}

IConfigurationSection mongoDb = builder.Configuration.GetSection("MongoDB");

builder.Services.AddRazorPages();
builder.Services.AddScoped<ConfigurationSeeder>();

builder.Services
    .AddIdentityServer(options =>
    {
        options.UserInteraction.ErrorUrl = "/Error";
    })
    // Clients, resources, scopes and allowed CORS origins are read from MongoDB.
    .AddConfigurationStore(mongoDb)
    // Authorization codes, refresh tokens and consents are written to MongoDB.
    .AddOperationalStore(mongoDb, cleanup =>
    {
        cleanup.Enable = true; // off by default
        cleanup.Interval = 3600; // seconds
    })
    .AddExtensionGrantValidator<TokenExchangeGrantValidator>()
    .AddTestUsers(SampleUsers.All)
    .AddDeveloperSigningCredential();

// An external login. AddGoogle, AddMicrosoftAccount and other providers plug in the same way: any scheme with a
// display name becomes a button on the login page.
builder.Services.AddAuthentication().AddOpenIdConnect("example-provider", "Example provider", options =>
{
    // Holds the external identity until ExternalLogin/Callback turns it into a local sign-in.
    options.SignInScheme = IdentityServerConstants.ExternalCookieAuthenticationScheme;
    options.SignOutScheme = IdentityServerConstants.SignoutScheme;

    options.Authority = "https://localhost:5004";
    options.ClientId = "sample-identity-server";
    options.ClientSecret = "external-secret";
    options.ResponseType = "code";
    options.CallbackPath = "/signin-external";
    options.SignedOutCallbackPath = "/signout-callback-external";
    options.Scope.Add("email");
    options.MapInboundClaims = false;
    options.GetClaimsFromUserInfoEndpoint = true;
    options.SaveTokens = true; // the ID token is needed to sign out of the provider

    // The user pressed Cancel at the provider, or the provider refused.
    options.Events.OnRemoteFailure = context =>
    {
        context.Response.Redirect("/Account/Login?externalLoginFailed=true");
        context.HandleResponse();
        return Task.CompletedTask;
    };
});

WebApplication app = builder.Build();

await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<ConfigurationSeeder>().SeedAsync();
}

app.UseHttpsRedirection();
app.MapStaticAssets();
app.UseRouting();
app.UseIdentityServer();

// Runs after UseIdentityServer, so it covers the pages but not the protocol endpoints, which set their own headers.
app.Use((context, next) =>
{
    context.Response.Headers.ContentSecurityPolicy =
        "default-src 'self'; object-src 'none'; frame-ancestors 'none'; base-uri 'self'";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    return next(context);
});

app.UseAuthorization();
app.MapRazorPages();

await app.RunAsync();
