// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using Open.IdentityServer.Models;

namespace Open.IdentityServer.MongoDB.Mappers
{
    /// <summary>
    /// Extension methods to map to/from entity/model for persisted grants.
    /// </summary>
    public static class PersistedGrantMappers
    {
        /// <summary>
        /// Maps an entity to a model.
        /// </summary>
        public static PersistedGrant ToModel(this Entities.PersistedGrant token)
        {
            return token == null ? null : new PersistedGrant
            {
                Key = token.Key,
                Type = token.Type,
                SubjectId = token.SubjectId,
                SessionId = token.SessionId,
                ClientId = token.ClientId,
                Description = token.Description,
                CreationTime = token.CreationTime,
                Expiration = token.Expiration,
                ConsumedTime = token.ConsumedTime,
                Data = token.Data
            };
        }

        /// <summary>
        /// Maps a model to an entity.
        /// </summary>
        public static Entities.PersistedGrant ToEntity(this PersistedGrant token)
        {
            if (token == null) return null;

            Entities.PersistedGrant entity = new Entities.PersistedGrant();
            token.UpdateEntity(entity);
            return entity;
        }

        /// <summary>
        /// Copies the values of a model onto an existing entity.
        /// </summary>
        public static void UpdateEntity(this PersistedGrant token, Entities.PersistedGrant target)
        {
            if (token == null || target == null) return;

            target.Key = token.Key;
            target.Type = token.Type;
            target.SubjectId = token.SubjectId;
            target.SessionId = token.SessionId;
            target.ClientId = token.ClientId;
            target.Description = token.Description;
            target.CreationTime = token.CreationTime;
            target.Expiration = token.Expiration;
            target.ConsumedTime = token.ConsumedTime;
            target.Data = token.Data;
        }
    }
}
