using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Open.IdentityServer.Tests.MongoDB.Endpoints
{
    public sealed record TokenReply(HttpStatusCode Status, string Error, string RefreshToken)
    {
        public bool Succeeded => Status == HttpStatusCode.OK;

        public static async Task<TokenReply> ReadAsync(HttpResponseMessage response)
        {
            string body = await response.Content.ReadAsStringAsync();

            if (response.StatusCode == HttpStatusCode.InternalServerError) return new TokenReply(response.StatusCode, null, null);

            using JsonDocument json = JsonDocument.Parse(body);
            return new TokenReply(response.StatusCode, Read(json, "error"), Read(json, "refresh_token"));
        }

        private static string Read(JsonDocument json, string property)
        {
            return json.RootElement.TryGetProperty(property, out JsonElement value) ? value.GetString() : null;
        }
    }
}
