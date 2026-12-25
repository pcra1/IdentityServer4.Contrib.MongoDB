// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using Open.IdentityServer.MongoDB.Entities;
using System.Linq;

namespace Open.IdentityServer.MongoDB.Mappers
{
    /// <summary>
    /// Extension methods to map to/from entity/model for API resources.
    /// </summary>
    public static class ApiResourceMappers
    {
        /// <summary>
        /// Maps an entity to a model.
        /// </summary>
        public static Models.ApiResource ToModel(this ApiResource resource)
        {
            return resource == null ? null : new Models.ApiResource
            {
                Enabled = resource.Enabled,
                Name = resource.Name,
                DisplayName = resource.DisplayName,
                Description = resource.Description,
                Properties = resource.Properties.ToDictionaryOrEmpty(),
                ApiSecrets = resource.Secrets.ToSecretModels(),
                Scopes = resource.Scopes.OrEmpty().ToList(),
                UserClaims = resource.UserClaims.ToClaimTypes()
            };
        }

        /// <summary>
        /// Maps a model to an entity.
        /// </summary>
        public static ApiResource ToEntity(this Models.ApiResource resource)
        {
            return resource == null ? null : new ApiResource
            {
                Enabled = resource.Enabled,
                Name = resource.Name,
                DisplayName = resource.DisplayName,
                Description = resource.Description,
                Properties = resource.Properties.ToDictionaryOrEmpty(),
                Secrets = resource.ApiSecrets.ToSecretEntities<ApiSecret>(),
                Scopes = resource.Scopes.OrEmpty().ToList(),
                UserClaims = resource.UserClaims.ToUserClaims<ApiResourceClaim>()
            };
        }
    }
}
