using System;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Open.IdentityServer.Tests.MongoDB
{
    /// <summary>
    /// A MongoDB database that is dropped after the tests.
    /// </summary>
    public sealed class TestDatabase : IAsyncDisposable
    {
        public string ConnectionString { get; } =
            Environment.GetEnvironmentVariable("MONGODB_CONNECTION_STRING") ?? "mongodb://localhost:27017";

        public string Name { get; } = $"IdentityServerTests-{Guid.NewGuid():N}";

        public async ValueTask DisposeAsync()
        {
            using MongoClient client = new MongoClient(ConnectionString);
            await client.DropDatabaseAsync(Name);
        }
    }
}
