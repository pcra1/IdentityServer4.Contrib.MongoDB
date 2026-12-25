// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using Open.IdentityServer.MongoDB.Entities;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Open.IdentityServer.MongoDB.Interfaces
{
    public interface IPersistedGrantDbContext : IDisposable
    {
        IQueryable<PersistedGrant> PersistedGrants { get; }

        Task Remove(Expression<Func<PersistedGrant, bool>> filter);

        Task RemoveExpired();

        Task InsertOrUpdate(Expression<Func<PersistedGrant, bool>> filter, PersistedGrant entity);

        /// <summary>
        /// Atomically removes the matching grants. Of several simultaneous calls for one grant, only one returns <c>true</c>.
        /// </summary>
        Task<bool> TryRemove(Expression<Func<PersistedGrant, bool>> filter);

        /// <summary>
        /// Atomically replaces the matching grant, and returns <c>false</c> without storing anything if there is none.
        /// </summary>
        Task<bool> TryReplace(Expression<Func<PersistedGrant, bool>> filter, PersistedGrant entity);
    }
}