using Open.IdentityServer.MongoDB.Entities;
using Open.IdentityServer.MongoDB.Mappers;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.Mappers
{
    public class ClientEntityDefaultsTest
    {
        [Fact]
        public void ToModel_WithoutNewerSettings_KeepsTheModelDefaults()
        {
            // Documents stored before 5.0 lack these elements, so the entity's own defaults apply to them.
            Models.Client defaults = new Models.Client();

            Models.Client mappedModel = new Client { ClientId = "client" }.ToModel();

            Assert.Equal(defaults.RequireRequestObject, mappedModel.RequireRequestObject);
            Assert.Empty(mappedModel.AllowedIdentityTokenSigningAlgorithms);
            Assert.Equal(defaults.CoordinateLifetimeWithUserSession, mappedModel.CoordinateLifetimeWithUserSession);
            Assert.Equal(defaults.RequirePushedAuthorization, mappedModel.RequirePushedAuthorization);
            Assert.Equal(defaults.PushedAuthorizationLifetime, mappedModel.PushedAuthorizationLifetime);
            Assert.Equal(defaults.RequireDPoP, mappedModel.RequireDPoP);
            Assert.Equal(defaults.DPoPValidationMode, mappedModel.DPoPValidationMode);
            Assert.Equal(defaults.DPoPClockSkew, mappedModel.DPoPClockSkew);
            Assert.Equal(defaults.CibaLifetime, mappedModel.CibaLifetime);
            Assert.Equal(defaults.PollingInterval, mappedModel.PollingInterval);
            Assert.Equal(defaults.InitiateLoginUri, mappedModel.InitiateLoginUri);
        }
    }
}
