// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using Open.IdentityServer.Models;
using Open.IdentityServer.MongoDB.Interfaces;
using Open.IdentityServer.MongoDB.Mappers;
using Open.IdentityServer.Stores;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Open.IdentityServer.MongoDB.Stores
{
    public class PersistedGrantStore : IPersistedGrantStore
    {
        private readonly IPersistedGrantDbContext _context;
        private readonly ILogger<PersistedGrantStore> _logger;

        public PersistedGrantStore(IPersistedGrantDbContext context, ILogger<PersistedGrantStore> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Saves or updates a grant. A grant with a consumed time is only stored if it exists and is not consumed yet.
        /// </summary>
        /// <exception cref="GrantAlreadyUsedException">The grant was consumed or removed in the meantime.</exception>
        public async Task StoreAsync(PersistedGrant token)
        {
            if (token.ConsumedTime.HasValue)
            {
                await ConsumeAsync(token);
                return;
            }

            try
            {
                _logger.LogDebug("Try to save or update {persistedGrantKey} in database", token.Key);
                await _context.InsertOrUpdate(t => t.Key == token.Key, token.ToEntity());
                _logger.LogDebug("{persistedGrantKey} stored in database", token.Key);
            }
            catch (Exception ex)
            {
                _logger.LogError(0, ex, "Exception storing persisted grant");
                throw;
            }
        }

        private async Task ConsumeAsync(PersistedGrant token)
        {
            bool consumed;

            try
            {
                consumed = await _context.TryReplace(t => t.Key == token.Key && t.ConsumedTime == null, token.ToEntity());
            }
            catch (Exception ex)
            {
                _logger.LogError(0, ex, "Exception consuming persisted grant");
                throw;
            }

            if (!consumed) throw new GrantAlreadyUsedException();

            _logger.LogDebug("{persistedGrantKey} consumed in database", token.Key);
        }

        public Task<PersistedGrant> GetAsync(string key)
        {
            var persistedGrant = _context.PersistedGrants.FirstOrDefault(x => x.Key == key);
            var model = persistedGrant.ToModel();

            _logger.LogDebug("{persistedGrantKey} found in database: {persistedGrantKeyFound}", key, model != null);

            return Task.FromResult(model);
        }

        public Task<IEnumerable<PersistedGrant>> GetAllAsync(PersistedGrantFilter filter)
        {
            Validate(filter);

            var persistedGrants = _context.PersistedGrants.Where(ToExpression(filter)).ToList();

            var model = persistedGrants.Select(x => x.ToModel());

            _logger.LogDebug($"{persistedGrants.Count} persisted grants found for filter: {filter}");

            return Task.FromResult(model);
        }

        public Task RemoveAsync(string key)
        {
            return TryRemoveAsync(key);
        }

        internal async Task<bool> TryRemoveAsync(string key)
        {
            _logger.LogDebug("removing {persistedGrantKey} persisted grant from database", key);

            try
            {
                return await _context.TryRemove(x => x.Key == key);
            }
            catch (Exception ex)
            {
                _logger.LogError(0, ex, "Exception removing persisted grant");
                throw;
            }
        }

        public async Task RemoveAllAsync(PersistedGrantFilter filter)
        {
            Validate(filter);
            
            _logger.LogDebug($"removing persisted grants from database for filter: {filter}");

            try
            {
                await _context.Remove(ToExpression(filter));
            }
            catch (Exception ex)
            {
                _logger.LogError(0, ex, "Exception removing persisted grants");
                throw;
            }
        }

        private static Expression<Func<Entities.PersistedGrant, bool>> ToExpression(PersistedGrantFilter filter)
        {
            List<string> clientIds = WithoutBlanks(filter.ClientIds);
            List<string> types = WithoutBlanks(filter.Types);

            return x => (string.IsNullOrWhiteSpace(filter.SubjectId) || x.SubjectId == filter.SubjectId) &&
                        (string.IsNullOrWhiteSpace(filter.SessionId) || x.SessionId == filter.SessionId) &&
                        (clientIds.Count == 0 || clientIds.Contains(x.ClientId)) &&
                        (types.Count == 0 || types.Contains(x.Type));
        }

        private static List<string> WithoutBlanks(IEnumerable<string> values)
        {
            return values.OrEmpty().Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        }

        private static void Validate(PersistedGrantFilter filter)
        {
            if (filter == null) throw new ArgumentNullException(nameof(filter));

            if (string.IsNullOrWhiteSpace(filter.SubjectId) &&
                string.IsNullOrWhiteSpace(filter.SessionId) &&
                WithoutBlanks(filter.ClientIds).Count == 0 &&
                WithoutBlanks(filter.Types).Count == 0)
            {
                throw new ArgumentException("No filter values set.", nameof(filter));
            }
        }
    }
}