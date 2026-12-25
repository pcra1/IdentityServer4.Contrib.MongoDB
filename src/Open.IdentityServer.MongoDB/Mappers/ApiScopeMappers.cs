// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using Open.IdentityServer.MongoDB.Entities;

namespace Open.IdentityServer.MongoDB.Mappers
{
    /// <summary>
    /// Extension methods to map to/from entity/model for API scopes.
    /// </summary>
    public static class ApiScopeMappers
    {
        /// <summary>
        /// Maps an entity to a model.
        /// </summary>
        public static Models.ApiScope ToModel(this ApiScope scope)
        {
            return scope == null ? null : new Models.ApiScope
            {
                Name = scope.Name,
                DisplayName = scope.DisplayName,
                Description = scope.Description,
                Required = scope.Required,
                Emphasize = scope.Emphasize,
                ShowInDiscoveryDocument = scope.ShowInDiscoveryDocument,
                UserClaims = scope.UserClaims.ToClaimTypes()
            };
        }

        /// <summary>
        /// Maps a model to an entity.
        /// </summary>
        public static ApiScope ToEntity(this Models.ApiScope scope)
        {
            return scope == null ? null : new ApiScope
            {
                Name = scope.Name,
                DisplayName = scope.DisplayName,
                Description = scope.Description,
                Required = scope.Required,
                Emphasize = scope.Emphasize,
                ShowInDiscoveryDocument = scope.ShowInDiscoveryDocument,
                UserClaims = scope.UserClaims.ToUserClaims<ApiScopeClaim>()
            };
        }
    }
}
