using System;
using System.Collections.Generic;
using System.Linq;
using Open.IdentityServer.MongoDB.Entities;
using Open.IdentityServer.MongoDB.Mappers;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.Mappers
{
    public class ClientMappersTest
    {
        [Fact]
        public void ToEntityAndBack_KeepsEveryStoredValue()
        {
            // Every value differs from the defaults of both the model and the entity,
            // so a property that a mapper forgets shows up as a difference.
            Models.Client original = new Models.Client
            {
                Enabled = false,
                ClientId = "client",
                ProtocolType = "protocol",
                ClientSecrets = { new Models.Secret("value", "description", new DateTime(2030, 1, 1)) { Type = "type" } },
                RequireClientSecret = false,
                ClientName = "name",
                Description = "description",
                ClientUri = "https://client",
                LogoUri = "https://logo",
                RequireConsent = true,
                AllowRememberConsent = false,
                AlwaysIncludeUserClaimsInIdToken = true,
                AllowedGrantTypes = { "client_credentials", "password" },
                RequirePkce = false,
                AllowPlainTextPkce = true,
                AllowAccessTokensViaBrowser = true,
                RedirectUris = { "https://redirect" },
                PostLogoutRedirectUris = { "https://post-logout" },
                FrontChannelLogoutUri = "https://front",
                FrontChannelLogoutSessionRequired = false,
                BackChannelLogoutUri = "https://back",
                BackChannelLogoutSessionRequired = false,
                AllowOfflineAccess = true,
                AllowedScopes = { "scope1", "scope2" },
                IdentityTokenLifetime = 1,
                AccessTokenLifetime = 2,
                AuthorizationCodeLifetime = 3,
                ConsentLifetime = 4,
                AbsoluteRefreshTokenLifetime = 5,
                SlidingRefreshTokenLifetime = 6,
                RefreshTokenUsage = Models.TokenUsage.ReUse,
                UpdateAccessTokenClaimsOnRefresh = true,
                RefreshTokenExpiration = Models.TokenExpiration.Sliding,
                AccessTokenType = Models.AccessTokenType.Reference,
                EnableLocalLogin = false,
                IdentityProviderRestrictions = { "idp" },
                IncludeJwtId = false,
                Claims = { new Models.ClientClaim("claim-type", "claim-value") },
                AlwaysSendClientClaims = true,
                ClientClaimsPrefix = "prefix_",
                PairWiseSubjectSalt = "salt",
                AllowedCorsOrigins = { "https://origin" },
                Properties = { { "key", "value" } },
                UserSsoLifetime = 7,
                UserCodeType = "code",
                DeviceCodeLifetime = 8,
                RequireRequestObject = true,
                AllowedIdentityTokenSigningAlgorithms = { "PS256" },
                CoordinateLifetimeWithUserSession = true,
                RequirePushedAuthorization = true,
                PushedAuthorizationLifetime = 9,
                RequireDPoP = true,
                DPoPValidationMode = 1,
                DPoPClockSkew = TimeSpan.FromMinutes(10),
                CibaLifetime = 11,
                PollingInterval = 12,
                InitiateLoginUri = "https://initiate"
            };

            Models.Client result = original.ToEntity().ToModel();

            Assert.Equivalent(original, result, strict: true);
        }

        [Fact]
        public void ToModel_WithClaims_MapsCorrectly()
        {
            Client toBeMapped = new Client
            {
                Claims = new List<ClientClaim> { new ClientClaim { Type = "type", Value = "value" } }
            };

            Models.ClientClaim claim = Assert.Single(toBeMapped.ToModel().Claims);

            Assert.Equal("type", claim.Type);
            Assert.Equal("value", claim.Value);
        }

        [Fact]
        public void ToModel_WithMissingCollections_MapsToEmptyCollections()
        {
            Models.Client mappedModel = new Client { ClientId = "client" }.ToModel();

            Assert.Empty(mappedModel.ClientSecrets);
            Assert.Empty(mappedModel.AllowedGrantTypes);
            Assert.Empty(mappedModel.AllowedScopes);
            Assert.Empty(mappedModel.Claims);
            Assert.Empty(mappedModel.Properties);
        }

        [Fact]
        public void Mappers_WithNull_ReturnNull()
        {
            Assert.Null(((Client)null).ToModel());
            Assert.Null(((Models.Client)null).ToEntity());
        }
    }
}
