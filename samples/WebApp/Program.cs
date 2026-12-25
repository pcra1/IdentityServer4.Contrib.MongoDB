using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using WebApp.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TokenRefresher>();
builder.Services.AddScoped<TokenRevoker>();
builder.Services.AddScoped<TokenExchanger>();
builder.Services.AddHttpClient<ApiClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddOpenIdConnect(options =>
    {
        ConfigureOidc(options);
        options.ResponseType = OpenIdConnectResponseType.Code; // with PKCE, which is on by default
    })
    // Legacy: only here to show the hybrid flow, which needs its own client and callback addresses.
    .AddOpenIdConnect(OidcSchemes.Hybrid, options =>
    {
        ConfigureOidc(options);
        options.ClientId = "web-app-hybrid";
        options.ResponseType = OpenIdConnectResponseType.CodeIdToken;
        options.CallbackPath = "/signin-oidc-hybrid";
        options.SignedOutCallbackPath = "/signout-callback-oidc-hybrid";
        options.RemoteSignOutPath = "/signout-oidc-hybrid";
    });

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages();

await app.RunAsync();

void ConfigureOidc(OpenIdConnectOptions options)
{
    builder.Configuration.Bind("Oidc", options);
    options.MapInboundClaims = false;
    options.TokenValidationParameters.NameClaimType = "name";
    options.GetClaimsFromUserInfoEndpoint = true;
    options.SaveTokens = true; // in the encrypted authentication cookie

    options.Scope.Clear();
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.Scope.Add("sample-api.read");
    options.Scope.Add("offline_access"); // asks for a refresh token

    // The user pressed Cancel or Don't allow.
    options.Events.OnAccessDenied = context =>
    {
        context.Response.Redirect("/?denied=true");
        context.HandleResponse();
        return Task.CompletedTask;
    };

    // Refreshing and signing out have to use the same client as the sign-in.
    options.Events.OnTicketReceived = context =>
    {
        context.Properties!.SetString(OidcSchemes.PropertyName, context.Scheme.Name);
        return Task.CompletedTask;
    };
}
