using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace Open.IdentityServer.Tests.MongoDB.Endpoints
{
    [Collection(TokenServerCollection.Name)]
    public class SingleUseGrantTest
    {
        private readonly TokenServer _server;

        public SingleUseGrantTest(TokenServer server)
        {
            _server = server;
        }

        [Fact]
        public async Task Code_UsedSimultaneously_IsRedeemedOnce()
        {
            string code = await _server.CreateCodeAsync();

            TokenReply[] replies = await _server.SendSimultaneouslyAsync(CodeRequest(code));

            AssertOnlyOneSucceeded(replies);
        }

        [Fact]
        public async Task OneTimeRefreshToken_UsedSimultaneously_IsAcceptedOnce()
        {
            string token = await _server.CreateRefreshTokenAsync(TokenServer.OneTimeClient);

            TokenReply[] replies = await _server.SendSimultaneouslyAsync(RefreshRequest(TokenServer.OneTimeClient, token));

            TokenReply success = AssertOnlyOneSucceeded(replies);
            Assert.NotEqual(token, success.RefreshToken);

            TokenReply next = await _server.SendAsync(RefreshRequest(TokenServer.OneTimeClient, success.RefreshToken));
            Assert.True(next.Succeeded);

            TokenReply replay = await _server.SendAsync(RefreshRequest(TokenServer.OneTimeClient, token));
            AssertAlreadyUsed(replay);
        }

        [Theory]
        [InlineData(TokenServer.ReusableClient)]
        [InlineData(TokenServer.LenientClient)] // its refresh token service accepts consumed tokens
        public async Task RefreshToken_ThatMayBeReused_CanBeUsedSimultaneously(string clientId)
        {
            string token = await _server.CreateRefreshTokenAsync(clientId);

            TokenReply[] replies = await _server.SendSimultaneouslyAsync(RefreshRequest(clientId, token));

            Assert.All(replies, reply => Assert.True(reply.Succeeded));
        }

        [Fact]
        public async Task OneTimeRefreshToken_AfterARejectedRequest_CanStillBeUsed()
        {
            string token = await _server.CreateRefreshTokenAsync(TokenServer.OneTimeClient);
            Dictionary<string, string> request = RefreshRequest(TokenServer.OneTimeClient, token);

            TokenReply rejected = await _server.SendAsync(
                new Dictionary<string, string>(request) { [TokenServer.RejectParameter] = "true" });
            TokenReply accepted = await _server.SendAsync(request);

            Assert.Equal("rejected", rejected.Error);
            Assert.True(accepted.Succeeded);
        }

        private static TokenReply AssertOnlyOneSucceeded(TokenReply[] replies)
        {
            TokenReply success = Assert.Single(replies, reply => reply.Succeeded);
            Assert.All(replies.Where(reply => !reply.Succeeded), AssertAlreadyUsed);
            return success;
        }

        private static void AssertAlreadyUsed(TokenReply reply)
        {
            Assert.Equal(HttpStatusCode.BadRequest, reply.Status);
            Assert.Equal("invalid_grant", reply.Error);
        }

        private static Dictionary<string, string> CodeRequest(string code)
        {
            return new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["client_id"] = TokenServer.OneTimeClient,
                ["code"] = code,
                ["redirect_uri"] = TokenServer.RedirectUri
            };
        }

        private static Dictionary<string, string> RefreshRequest(string clientId, string token)
        {
            return new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = clientId,
                ["refresh_token"] = token
            };
        }
    }
}
