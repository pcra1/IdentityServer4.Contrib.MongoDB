using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace WebApp.Services;

public sealed record Caller(string? SubjectId, string? ClientId, IReadOnlyList<string> Scopes);

/// <summary>Calls the sample API with the signed-in user's access token.</summary>
public sealed class ApiClient(HttpClient http, IHttpContextAccessor httpContextAccessor)
{
    /// <param name="accessToken">Another token to use instead of the signed-in user's.</param>
    /// <returns>The caller as the API sees it, or null when the API rejects the access token.</returns>
    public async Task<Caller?> GetCallerAsync(
        CancellationToken cancellationToken, string? accessToken = null)
    {
        accessToken ??= await httpContextAccessor.HttpContext!.GetTokenAsync("access_token");

        using HttpRequestMessage request = new(HttpMethod.Get, "/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using HttpResponseMessage response = await http.SendAsync(request, cancellationToken);
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Caller>(cancellationToken);
    }
}
