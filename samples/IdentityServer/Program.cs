using IdentityServer.Configuration;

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
    .AddTestUsers(SampleUsers.All)
    .AddDeveloperSigningCredential();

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
