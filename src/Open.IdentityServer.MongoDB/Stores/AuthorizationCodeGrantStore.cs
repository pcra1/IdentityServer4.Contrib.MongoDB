// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using System.Collections.Generic;
using System.Threading.Tasks;
using Open.IdentityServer.Models;
using Open.IdentityServer.Stores;

namespace Open.IdentityServer.MongoDB.Stores
{
    /// <summary>
    /// Stores authorization codes. Open.IdentityServer redeems a code by removing it, so removing a code
    /// that is already gone throws instead of being ignored.
    /// </summary>
    internal sealed class AuthorizationCodeGrantStore : IPersistedGrantStore
    {
        private readonly PersistedGrantStore _grants;

        public AuthorizationCodeGrantStore(PersistedGrantStore grants)
        {
            _grants = grants;
        }

        public async Task RemoveAsync(string key)
        {
            if (!await _grants.TryRemoveAsync(key)) throw new GrantAlreadyUsedException();
        }

        public Task StoreAsync(PersistedGrant grant) => _grants.StoreAsync(grant);

        public Task<PersistedGrant> GetAsync(string key) => _grants.GetAsync(key);

        public Task<IEnumerable<PersistedGrant>> GetAllAsync(PersistedGrantFilter filter) => _grants.GetAllAsync(filter);

        public Task RemoveAllAsync(PersistedGrantFilter filter) => _grants.RemoveAllAsync(filter);
    }
}
