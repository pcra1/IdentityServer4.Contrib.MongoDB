using System;
using System.Threading.Tasks;
using MongoDB.Driver;
using Open.IdentityServer.MongoDB.Configuration;
using Open.IdentityServer.MongoDB.DbContexts;
using Open.IdentityServer.MongoDB.Entities;
using Open.IdentityServer.Tests.MongoDB.Endpoints;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.DbContexts
{
    [Collection(TokenServerCollection.Name)]
    public sealed class PersistedGrantDbContextTest : IAsyncDisposable
    {
        private readonly TestDatabase _database = new TestDatabase();

        public ValueTask DisposeAsync() => _database.DisposeAsync();

        [Fact]
        public async Task TryMethods_WithUnacknowledgedWrites_ReportWhetherAGrantMatched()
        {
            MongoUrlBuilder url = new MongoUrlBuilder(_database.ConnectionString) { W = 0 };
            using PersistedGrantDbContext context = new PersistedGrantDbContext(
                Microsoft.Extensions.Options.Options.Create(new MongoDBConfiguration
                {
                    ConnectionString = url.ToString(),
                    Database = _database.Name
                }));
            PersistedGrant grant = new PersistedGrant { Key = "key" };

            Assert.False(await context.TryReplace(x => x.Key == "key", grant));
            Assert.False(await context.TryRemove(x => x.Key == "key"));

            await context.InsertOrUpdate(x => x.Key == "key", grant);

            Assert.True(await context.TryReplace(x => x.Key == "key", grant));
            Assert.True(await context.TryRemove(x => x.Key == "key"));
            Assert.False(await context.TryRemove(x => x.Key == "key"));
        }
    }
}
