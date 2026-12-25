using MongoDB.Driver;
using Open.IdentityServer.MongoDB.Configuration;
using Open.IdentityServer.MongoDB.DbContexts;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.DbContexts
{
    public class MongoDBContextBaseTest
    {
        [Theory]
        [InlineData("mongodb://localhost", false)]
        [InlineData("mongodb://localhost/?tls=false", false)]
        [InlineData("mongodb://localhost/?tls=true", true)]
        public void WithoutSslSettings_UsesTlsFromTheConnectionString(string connectionString, bool expected)
        {
            Assert.Equal(expected, UsesTls(connectionString, null));
        }

        [Fact]
        public void WithSslSettings_UsesTls()
        {
            Assert.True(UsesTls("mongodb://localhost", new SslSettings()));
        }

        private static bool UsesTls(string connectionString, SslSettings sslSettings)
        {
            MongoDBConfiguration configuration = new MongoDBConfiguration
            {
                ConnectionString = connectionString,
                Database = "test",
                SslSettings = sslSettings
            };

            using TestDbContext context = new TestDbContext(configuration);

            return context.UsesTls;
        }

        private class TestDbContext : MongoDBContextBase
        {
            public TestDbContext(MongoDBConfiguration configuration)
                : base(Microsoft.Extensions.Options.Options.Create(configuration))
            {
            }

            public bool UsesTls => Database.Client.Settings.UseTls;
        }
    }
}
