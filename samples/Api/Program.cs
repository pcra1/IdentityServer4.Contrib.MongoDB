using System.Security.Claims;
using Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Authority"];
        options.Audience = "sample-api";
        options.MapInboundClaims = false; // keep the short claim names, such as sub
        options.TokenValidationParameters.ValidTypes = ["at+jwt"]; // accept access tokens only
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("read", policy => policy.RequireClaim("scope", "sample-api.read"));

// The browser app calls this API directly. Its origin is allowed here for the API,
// and in MongoDB for the identity server.
string[] allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins).WithHeaders("Authorization")));

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/me", (ClaimsPrincipal user) => new Caller(
        user.FindFirstValue("sub"),
        user.FindFirstValue("client_id"),
        user.FindAll("scope").Select(claim => claim.Value).ToArray()))
    .RequireAuthorization("read");

await app.RunAsync();
