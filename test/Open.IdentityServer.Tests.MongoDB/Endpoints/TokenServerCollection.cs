using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.Endpoints
{
    /// <summary>
    /// Shares one server, because the MongoDB driver allows AddOperationalStore only once per process,
    /// and only before anything else uses the grant entity.
    /// </summary>
    [CollectionDefinition(Name)]
    public sealed class TokenServerCollection : ICollectionFixture<TokenServer>
    {
        public const string Name = "Token server";
    }
}
