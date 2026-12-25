using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Open.IdentityServer.Models;
using Open.IdentityServer.Services;
using Open.IdentityServer.Stores;
using Open.IdentityServer.Stores.Serialization;
using Open.IdentityServer.Validation;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.Endpoints
{
    /// <summary>
    /// An identity server that keeps its grants in MongoDB.
    /// </summary>
    public sealed class TokenServer : IAsyncLifetime
    {
        public const string OneTimeClient = "one-time";
        public const string ReusableClient = "reusable";
        public const string LenientClient = "lenient";
        public const string RejectParameter = "reject";
        public const string RedirectUri = "https://client.example/callback";

        private const string Scope = "api";

        private readonly TestDatabase _database = new TestDatabase();
        private readonly ReadBarrier _reads = new ReadBarrier();
        private WebApplication _app;
        private HttpClient _http;

        public async ValueTask InitializeAsync()
        {
            // The barrier blocks a thread for each request.
            ThreadPool.GetMinThreads(out int _, out int completionPortThreads);
            ThreadPool.SetMinThreads(32, completionPortThreads);

            WebApplicationBuilder builder = WebApplication.CreateBuilder();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Logging.ClearProviders();

            builder.Services.AddSingleton<IPersistentGrantSerializer>(
                new SynchronizedSerializer(new PersistentGrantSerializer(), _reads));
            builder.Services.AddTransient<IRefreshTokenService, LenientRefreshTokenService>();

            builder.Services.AddIdentityServer()
                .AddInMemoryClients(new[]
                {
                    CreateClient(OneTimeClient, TokenUsage.OneTimeOnly),
                    CreateClient(ReusableClient, TokenUsage.ReUse),
                    CreateClient(LenientClient, TokenUsage.OneTimeOnly)
                })
                .AddInMemoryApiScopes(new[] { new ApiScope(Scope) })
                .AddCustomTokenRequestValidator<RejectingValidator>()
                .AddDeveloperSigningCredential(persistKey: false)
                .AddOperationalStore(options =>
                {
                    options.ConnectionString = _database.ConnectionString;
                    options.Database = _database.Name;
                });

            _app = builder.Build();
            _app.UseIdentityServer();
            await _app.StartAsync();

            _http = new HttpClient { BaseAddress = new Uri(_app.Urls.Single()) };
        }

        public async ValueTask DisposeAsync()
        {
            _http.Dispose();
            await _app.DisposeAsync();
            await _database.DisposeAsync();
        }

        public async Task<string> CreateCodeAsync()
        {
            using IServiceScope scope = _app.Services.CreateScope();
            IAuthorizationCodeStore codes = scope.ServiceProvider.GetRequiredService<IAuthorizationCodeStore>();

            return await codes.StoreAuthorizationCodeAsync(new AuthorizationCode
            {
                ClientId = OneTimeClient,
                CreationTime = DateTime.UtcNow,
                Lifetime = 300,
                Subject = CreateSubject(),
                RedirectUri = RedirectUri,
                RequestedScopes = new[] { Scope, IdentityServerConstants.StandardScopes.OfflineAccess }
            });
        }

        public async Task<string> CreateRefreshTokenAsync(string clientId)
        {
            using IServiceScope scope = _app.Services.CreateScope();
            IRefreshTokenStore tokens = scope.ServiceProvider.GetRequiredService<IRefreshTokenStore>();

            return await tokens.StoreRefreshTokenAsync(new RefreshToken
            {
                ClientId = clientId,
                CreationTime = DateTime.UtcNow,
                Lifetime = 300,
                Subject = CreateSubject(),
                AuthorizedScopes = new[] { Scope, IdentityServerConstants.StandardScopes.OfflineAccess }
            });
        }

        public async Task<TokenReply> SendAsync(IReadOnlyDictionary<string, string> parameters)
        {
            using FormUrlEncodedContent content = new FormUrlEncodedContent(parameters);
            using HttpResponseMessage response = await _http.PostAsync("/connect/token", content);
            return await TokenReply.ReadAsync(response);
        }

        /// <summary>
        /// Sends the same request several times, and lets no request continue until all of them have read the grant.
        /// </summary>
        public async Task<TokenReply[]> SendSimultaneouslyAsync(IReadOnlyDictionary<string, string> parameters)
        {
            const int requests = 8;

            using CountdownEvent pendingReads = _reads.Expect(requests);
            TokenReply[] replies = await Task.WhenAll(Enumerable.Range(0, requests).Select(_ => SendAsync(parameters)));

            Assert.True(pendingReads.IsSet, "Not every request read the grant.");
            return replies;
        }

        private static Client CreateClient(string clientId, TokenUsage refreshTokenUsage)
        {
            return new Client
            {
                ClientId = clientId,
                RequireClientSecret = false,
                RequirePkce = false,
                AllowedGrantTypes = GrantTypes.Code,
                RedirectUris = { RedirectUri },
                AllowedScopes = { Scope },
                AllowOfflineAccess = true,
                RefreshTokenUsage = refreshTokenUsage
            };
        }

        private static ClaimsPrincipal CreateSubject()
        {
            IdentityServerUser user = new IdentityServerUser("alice")
            {
                IdentityProvider = IdentityServerConstants.LocalIdentityProvider,
                AuthenticationTime = DateTime.UtcNow
            };

            return user.CreatePrincipal();
        }

        private sealed class ReadBarrier
        {
            private CountdownEvent _pendingReads;

            public CountdownEvent Expect(int reads)
            {
                _pendingReads = new CountdownEvent(reads);
                return _pendingReads;
            }

            public void Wait()
            {
                CountdownEvent pendingReads = _pendingReads;

                if (pendingReads == null || pendingReads.IsSet) return;

                pendingReads.Signal();
                pendingReads.Wait(TimeSpan.FromSeconds(10));
            }
        }

        private sealed class SynchronizedSerializer : IPersistentGrantSerializer
        {
            private readonly IPersistentGrantSerializer _inner;
            private readonly ReadBarrier _reads;

            public SynchronizedSerializer(IPersistentGrantSerializer inner, ReadBarrier reads)
            {
                _inner = inner;
                _reads = reads;
            }

            public string Serialize<T>(T value) => _inner.Serialize(value);

            public T Deserialize<T>(string json)
            {
                T value = _inner.Deserialize<T>(json);
                _reads.Wait();
                return value;
            }
        }

        private sealed class LenientRefreshTokenService : DefaultRefreshTokenService
        {
            public LenientRefreshTokenService(
                IRefreshTokenStore refreshTokenStore,
                IProfileService profile,
                TimeProvider clock,
                ITelemetryService telemetry,
                ILogger<DefaultRefreshTokenService> logger)
                : base(refreshTokenStore, profile, clock, telemetry, logger)
            {
            }

            protected override Task<bool> AcceptConsumedTokenAsync(RefreshToken refreshToken)
            {
                return Task.FromResult(refreshToken.ClientId == LenientClient);
            }
        }

        private sealed class RejectingValidator : ICustomTokenRequestValidator
        {
            public Task ValidateAsync(CustomTokenRequestValidationContext context)
            {
                if (context.Result.ValidatedRequest.Raw[RejectParameter] != null)
                {
                    context.Result.IsError = true;
                    context.Result.Error = "rejected";
                }

                return Task.CompletedTask;
            }
        }
    }
}
