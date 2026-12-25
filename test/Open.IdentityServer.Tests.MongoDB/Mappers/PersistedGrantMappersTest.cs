using System;
using Open.IdentityServer.MongoDB.Mappers;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.Mappers
{
    public class PersistedGrantMappersTest
    {
        private static Models.PersistedGrant CreateGrant()
        {
            return new Models.PersistedGrant
            {
                Key = "key",
                Type = "type",
                SubjectId = "subject",
                SessionId = "session",
                ClientId = "client",
                Description = "description",
                CreationTime = new DateTime(2030, 1, 1),
                Expiration = new DateTime(2030, 1, 2),
                ConsumedTime = new DateTime(2030, 1, 3),
                Data = "data"
            };
        }

        [Fact]
        public void ToEntityAndBack_KeepsEveryStoredValue()
        {
            Models.PersistedGrant original = CreateGrant();

            Assert.Equivalent(original, original.ToEntity().ToModel(), strict: true);
        }

        [Fact]
        public void UpdateEntity_OverwritesExistingValues()
        {
            Open.IdentityServer.MongoDB.Entities.PersistedGrant target = new Open.IdentityServer.MongoDB.Entities.PersistedGrant
            {
                Key = "old",
                Data = "old"
            };

            CreateGrant().UpdateEntity(target);

            Assert.Equivalent(CreateGrant().ToEntity(), target, strict: true);
        }
    }
}
