// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using Open.IdentityServer.MongoDB.Entities;

namespace Open.IdentityServer.MongoDB.Mappers
{
    /// <summary>
    /// Extension methods to map to/from entity/model for identity resources.
    /// </summary>
    public static class IdentityResourceMappers
    {
        /// <summary>
        /// Maps an entity to a model.
        /// </summary>
        public static Models.IdentityResource ToModel(this IdentityResource resource)
        {
            return resource == null ? null : new Models.IdentityResource
            {
                Enabled = resource.Enabled,
                Name = resource.Name,
                DisplayName = resource.DisplayName,
                Description = resource.Description,
                Required = resource.Required,
                Emphasize = resource.Emphasize,
                ShowInDiscoveryDocument = resource.ShowInDiscoveryDocument,
                UserClaims = resource.UserClaims.ToClaimTypes(),
                Properties = resource.Properties.ToDictionaryOrEmpty()
            };
        }

        /// <summary>
        /// Maps a model to an entity.
        /// </summary>
        public static IdentityResource ToEntity(this Models.IdentityResource resource)
        {
            return resource == null ? null : new IdentityResource
            {
                Enabled = resource.Enabled,
                Name = resource.Name,
                DisplayName = resource.DisplayName,
                Description = resource.Description,
                Required = resource.Required,
                Emphasize = resource.Emphasize,
                ShowInDiscoveryDocument = resource.ShowInDiscoveryDocument,
                UserClaims = resource.UserClaims.ToUserClaims<IdentityClaim>(),
                Properties = resource.Properties.ToDictionaryOrEmpty()
            };
        }
    }
}
