// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using Open.IdentityServer.MongoDB.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Open.IdentityServer.MongoDB.Mappers
{
    /// <summary>
    /// Null-tolerant helpers shared by the entity/model mappers.
    /// Documents written by older versions can lack a collection, so a missing one maps to an empty one.
    /// </summary>
    internal static class MappingExtensions
    {
        public static IEnumerable<T> OrEmpty<T>(this IEnumerable<T> source)
        {
            return source ?? Enumerable.Empty<T>();
        }

        public static Dictionary<string, string> ToDictionaryOrEmpty(this IDictionary<string, string> source)
        {
            return source == null ? new Dictionary<string, string>() : new Dictionary<string, string>(source);
        }

        public static HashSet<string> ToClaimTypes(this IEnumerable<UserClaim> claims)
        {
            return new HashSet<string>(claims.OrEmpty().Select(x => x.Type));
        }

        public static List<TClaim> ToUserClaims<TClaim>(this IEnumerable<string> claimTypes)
            where TClaim : UserClaim, new()
        {
            return claimTypes.OrEmpty().Select(x => new TClaim { Type = x }).ToList();
        }

        public static List<Models.Secret> ToSecretModels(this IEnumerable<Secret> secrets)
        {
            return secrets.OrEmpty().Select(ToSecretModel).ToList();
        }

        public static List<TSecret> ToSecretEntities<TSecret>(this IEnumerable<Models.Secret> secrets)
            where TSecret : Secret, new()
        {
            return secrets.OrEmpty().Select(ToSecretEntity<TSecret>).ToList();
        }

        private static Models.Secret ToSecretModel(Secret secret)
        {
            return secret == null ? null : new Models.Secret
            {
                Description = secret.Description,
                Value = secret.Value,
                Expiration = secret.Expiration,
                Type = secret.Type
            };
        }

        private static TSecret ToSecretEntity<TSecret>(Models.Secret secret)
            where TSecret : Secret, new()
        {
            return secret == null ? null : new TSecret
            {
                Description = secret.Description,
                Value = secret.Value,
                Expiration = secret.Expiration,
                Type = secret.Type
            };
        }
    }
}
