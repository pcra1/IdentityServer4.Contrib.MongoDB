// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using Open.IdentityServer.MongoDB.Entities;
using System.Linq;

namespace Open.IdentityServer.MongoDB.Mappers
{
    /// <summary>
    /// Extension methods to map to/from entity/model for clients.
    /// </summary>
    public static class ClientMappers
    {
        /// <summary>
        /// Maps an entity to a model.
        /// </summary>
        public static Models.Client ToModel(this Client client)
        {
            return client == null ? null : new Models.Client
            {
                Enabled = client.Enabled,
                ClientId = client.ClientId,
                ProtocolType = client.ProtocolType,
                ClientSecrets = client.ClientSecrets.ToSecretModels(),
                RequireClientSecret = client.RequireClientSecret,
                ClientName = client.ClientName,
                Description = client.Description,
                ClientUri = client.ClientUri,
                LogoUri = client.LogoUri,
                RequireConsent = client.RequireConsent,
                AllowRememberConsent = client.AllowRememberConsent,
                AlwaysIncludeUserClaimsInIdToken = client.AlwaysIncludeUserClaimsInIdToken,
                AllowedGrantTypes = client.AllowedGrantTypes.OrEmpty().Select(x => x.GrantType).ToList(),
                RequirePkce = client.RequirePkce,
                AllowPlainTextPkce = client.AllowPlainTextPkce,
                AllowAccessTokensViaBrowser = client.AllowAccessTokensViaBrowser,
                RedirectUris = client.RedirectUris.OrEmpty().Select(x => x.RedirectUri).ToList(),
                PostLogoutRedirectUris = client.PostLogoutRedirectUris.OrEmpty().Select(x => x.PostLogoutRedirectUri).ToList(),
                FrontChannelLogoutUri = client.FrontChannelLogoutUri,
                FrontChannelLogoutSessionRequired = client.FrontChannelLogoutSessionRequired,
                BackChannelLogoutUri = client.BackChannelLogoutUri,
                BackChannelLogoutSessionRequired = client.BackChannelLogoutSessionRequired,
                AllowOfflineAccess = client.AllowOfflineAccess,
                AllowedScopes = client.AllowedScopes.OrEmpty().Select(x => x.Scope).ToList(),
                IdentityTokenLifetime = client.IdentityTokenLifetime,
                AccessTokenLifetime = client.AccessTokenLifetime,
                AuthorizationCodeLifetime = client.AuthorizationCodeLifetime,
                ConsentLifetime = client.ConsentLifetime,
                AbsoluteRefreshTokenLifetime = client.AbsoluteRefreshTokenLifetime,
                SlidingRefreshTokenLifetime = client.SlidingRefreshTokenLifetime,
                RefreshTokenUsage = (Models.TokenUsage)client.RefreshTokenUsage,
                UpdateAccessTokenClaimsOnRefresh = client.UpdateAccessTokenClaimsOnRefresh,
                RefreshTokenExpiration = (Models.TokenExpiration)client.RefreshTokenExpiration,
                AccessTokenType = (Models.AccessTokenType)client.AccessTokenType,
                EnableLocalLogin = client.EnableLocalLogin,
                IdentityProviderRestrictions = client.IdentityProviderRestrictions.OrEmpty().Select(x => x.Provider).ToList(),
                IncludeJwtId = client.IncludeJwtId,
                Claims = client.Claims.OrEmpty().Select(x => new Models.ClientClaim(x.Type, x.Value)).ToList(),
                AlwaysSendClientClaims = client.AlwaysSendClientClaims,
                ClientClaimsPrefix = client.ClientClaimsPrefix,
                PairWiseSubjectSalt = client.PairWiseSubjectSalt,
                AllowedCorsOrigins = client.AllowedCorsOrigins.OrEmpty().Select(x => x.Origin).ToList(),
                Properties = client.Properties.OrEmpty().ToDictionary(x => x.Key, x => x.Value),
                UserSsoLifetime = client.UserSsoLifetime,
                UserCodeType = client.UserCodeType,
                DeviceCodeLifetime = client.DeviceCodeLifetime,
                AllowedIdentityTokenSigningAlgorithms = client.AllowedIdentityTokenSigningAlgorithms.OrEmpty().ToList(),
                RequireRequestObject = client.RequireRequestObject,
                CoordinateLifetimeWithUserSession = client.CoordinateLifetimeWithUserSession,
                RequirePushedAuthorization = client.RequirePushedAuthorization,
                PushedAuthorizationLifetime = client.PushedAuthorizationLifetime,
                RequireDPoP = client.RequireDPoP,
                DPoPValidationMode = client.DPoPValidationMode,
                DPoPClockSkew = client.DPoPClockSkew,
                CibaLifetime = client.CibaLifetime,
                PollingInterval = client.PollingInterval,
                InitiateLoginUri = client.InitiateLoginUri
            };
        }

        /// <summary>
        /// Maps a model to an entity.
        /// </summary>
        public static Client ToEntity(this Models.Client client)
        {
            return client == null ? null : new Client
            {
                Enabled = client.Enabled,
                ClientId = client.ClientId,
                ProtocolType = client.ProtocolType,
                ClientSecrets = client.ClientSecrets.ToSecretEntities<ClientSecret>(),
                RequireClientSecret = client.RequireClientSecret,
                ClientName = client.ClientName,
                Description = client.Description,
                ClientUri = client.ClientUri,
                LogoUri = client.LogoUri,
                RequireConsent = client.RequireConsent,
                AllowRememberConsent = client.AllowRememberConsent,
                AlwaysIncludeUserClaimsInIdToken = client.AlwaysIncludeUserClaimsInIdToken,
                AllowedGrantTypes = client.AllowedGrantTypes.OrEmpty().Select(x => new ClientGrantType { GrantType = x }).ToList(),
                RequirePkce = client.RequirePkce,
                AllowPlainTextPkce = client.AllowPlainTextPkce,
                AllowAccessTokensViaBrowser = client.AllowAccessTokensViaBrowser,
                RedirectUris = client.RedirectUris.OrEmpty().Select(x => new ClientRedirectUri { RedirectUri = x }).ToList(),
                PostLogoutRedirectUris = client.PostLogoutRedirectUris.OrEmpty().Select(x => new ClientPostLogoutRedirectUri { PostLogoutRedirectUri = x }).ToList(),
                FrontChannelLogoutUri = client.FrontChannelLogoutUri,
                FrontChannelLogoutSessionRequired = client.FrontChannelLogoutSessionRequired,
                BackChannelLogoutUri = client.BackChannelLogoutUri,
                BackChannelLogoutSessionRequired = client.BackChannelLogoutSessionRequired,
                AllowOfflineAccess = client.AllowOfflineAccess,
                AllowedScopes = client.AllowedScopes.OrEmpty().Select(x => new ClientScope { Scope = x }).ToList(),
                IdentityTokenLifetime = client.IdentityTokenLifetime,
                AccessTokenLifetime = client.AccessTokenLifetime,
                AuthorizationCodeLifetime = client.AuthorizationCodeLifetime,
                ConsentLifetime = client.ConsentLifetime,
                AbsoluteRefreshTokenLifetime = client.AbsoluteRefreshTokenLifetime,
                SlidingRefreshTokenLifetime = client.SlidingRefreshTokenLifetime,
                RefreshTokenUsage = (int)client.RefreshTokenUsage,
                UpdateAccessTokenClaimsOnRefresh = client.UpdateAccessTokenClaimsOnRefresh,
                RefreshTokenExpiration = (int)client.RefreshTokenExpiration,
                AccessTokenType = (int)client.AccessTokenType,
                EnableLocalLogin = client.EnableLocalLogin,
                IdentityProviderRestrictions = client.IdentityProviderRestrictions.OrEmpty().Select(x => new ClientIdPRestriction { Provider = x }).ToList(),
                IncludeJwtId = client.IncludeJwtId,
                Claims = client.Claims.OrEmpty().Select(x => new ClientClaim { Type = x.Type, Value = x.Value }).ToList(),
                AlwaysSendClientClaims = client.AlwaysSendClientClaims,
                ClientClaimsPrefix = client.ClientClaimsPrefix,
                PairWiseSubjectSalt = client.PairWiseSubjectSalt,
                AllowedCorsOrigins = client.AllowedCorsOrigins.OrEmpty().Select(x => new ClientCorsOrigin { Origin = x }).ToList(),
                Properties = client.Properties.OrEmpty().Select(x => new ClientProperty { Key = x.Key, Value = x.Value }).ToList(),
                UserSsoLifetime = client.UserSsoLifetime,
                UserCodeType = client.UserCodeType,
                DeviceCodeLifetime = client.DeviceCodeLifetime,
                AllowedIdentityTokenSigningAlgorithms = client.AllowedIdentityTokenSigningAlgorithms.OrEmpty().ToList(),
                RequireRequestObject = client.RequireRequestObject,
                CoordinateLifetimeWithUserSession = client.CoordinateLifetimeWithUserSession,
                RequirePushedAuthorization = client.RequirePushedAuthorization,
                PushedAuthorizationLifetime = client.PushedAuthorizationLifetime,
                RequireDPoP = client.RequireDPoP,
                DPoPValidationMode = client.DPoPValidationMode,
                DPoPClockSkew = client.DPoPClockSkew,
                CibaLifetime = client.CibaLifetime,
                PollingInterval = client.PollingInterval,
                InitiateLoginUri = client.InitiateLoginUri
            };
        }
    }
}
