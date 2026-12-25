using System;
using IdentityServer4.MongoDB.Mappers;
using Xunit;

namespace IdentityServer4.Tests.MongoDB.Mappers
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
                ClientId = "client",
                CreationTime = new DateTime(2030, 1, 1),
                Expiration = new DateTime(2030, 1, 2),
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
            IdentityServer4.MongoDB.Entities.PersistedGrant target = new IdentityServer4.MongoDB.Entities.PersistedGrant
            {
                Key = "old",
                Data = "old"
            };

            CreateGrant().UpdateEntity(target);

            Assert.Equivalent(CreateGrant().ToEntity(), target, strict: true);
        }
    }
}
