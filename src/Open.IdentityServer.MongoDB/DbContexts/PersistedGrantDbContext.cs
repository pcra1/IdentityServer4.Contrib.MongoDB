// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using Open.IdentityServer.MongoDB.Configuration;
using Open.IdentityServer.MongoDB.Entities;
using Open.IdentityServer.MongoDB.Interfaces;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Open.IdentityServer.MongoDB.DbContexts
{
    public class PersistedGrantDbContext : MongoDBContextBase, IPersistedGrantDbContext
    {
        private readonly IMongoCollection<PersistedGrant> _persistedGrants;
        private readonly IMongoCollection<PersistedGrant> _acknowledgedGrants;

        public PersistedGrantDbContext(IOptions<MongoDBConfiguration> settings)
            : base(settings)
        {
            _persistedGrants = Database.GetCollection<PersistedGrant>(Constants.TableNames.PersistedGrant);

            // Without acknowledgement (w=0), MongoDB doesn't report whether a write matched a grant.
            _acknowledgedGrants = _persistedGrants.Settings.WriteConcern.IsAcknowledged
                ? _persistedGrants
                : _persistedGrants.WithWriteConcern(WriteConcern.Acknowledged);

            CreateIndexes();
        }

        private void CreateIndexes()
        {
            var indexOptions = new CreateIndexOptions() { Background = true };
            var builder = Builders<PersistedGrant>.IndexKeys;

            var keyIndexModel = new CreateIndexModel<PersistedGrant>(builder.Ascending(_ => _.Key), indexOptions);
            var subIndexModel = new CreateIndexModel<PersistedGrant>(builder.Ascending(_ => _.SubjectId), indexOptions);
            var clientIdSubIndexModel = new CreateIndexModel<PersistedGrant>(
              builder.Combine(
                  builder.Ascending(_ => _.ClientId),
                  builder.Ascending(_ => _.SubjectId)),
              indexOptions);

            var clientIdSubTypeIndexModel = new CreateIndexModel<PersistedGrant>(
              builder.Combine(
                  builder.Ascending(_ => _.ClientId),
                  builder.Ascending(_ => _.SubjectId),
                  builder.Ascending(_ => _.Type)),
              indexOptions);

            _persistedGrants.Indexes.CreateOne(keyIndexModel);
            _persistedGrants.Indexes.CreateOne(subIndexModel);
            _persistedGrants.Indexes.CreateOne(clientIdSubIndexModel);
            _persistedGrants.Indexes.CreateOne(clientIdSubTypeIndexModel);
        }

        public IQueryable<PersistedGrant> PersistedGrants
        {
            get { return _persistedGrants.AsQueryable(); }
        }

        public Task Remove(Expression<Func<PersistedGrant, bool>> filter)
        {
            return _persistedGrants.DeleteManyAsync(filter);
        }

        public Task RemoveExpired()
        {
            return Remove(x => x.Expiration < DateTime.UtcNow);
        }

        public Task InsertOrUpdate(Expression<Func<PersistedGrant, bool>> filter, PersistedGrant entity)
        {
            return _persistedGrants.ReplaceOneAsync(filter, entity, new ReplaceOptions() {IsUpsert = true});
        }

        public async Task<bool> TryRemove(Expression<Func<PersistedGrant, bool>> filter)
        {
            DeleteResult result = await _acknowledgedGrants.DeleteManyAsync(filter);
            return result.DeletedCount > 0;
        }

        public async Task<bool> TryReplace(Expression<Func<PersistedGrant, bool>> filter, PersistedGrant entity)
        {
            ReplaceOneResult result = await _acknowledgedGrants.ReplaceOneAsync(filter, entity);
            return result.MatchedCount > 0;
        }
    }
}