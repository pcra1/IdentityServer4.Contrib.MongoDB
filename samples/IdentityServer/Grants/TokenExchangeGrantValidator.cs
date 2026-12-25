using Open.IdentityServer.Models;
using Open.IdentityServer.Validation;

namespace IdentityServer.Grants;

/// <summary>
/// A custom grant type: a small version of OAuth 2.0 Token Exchange (RFC 8693). A client swaps a user's access token
/// for its own token, which acts for the same user and can't do more than the first one.
/// </summary>
public sealed class TokenExchangeGrantValidator(ITokenValidator tokenValidator) : IExtensionGrantValidator
{
    public const string TokenExchange = "urn:ietf:params:oauth:grant-type:token-exchange";
    private const string AccessTokenType = "urn:ietf:params:oauth:token-type:access_token";

    public string GrantType => TokenExchange;

    public async Task ValidateAsync(ExtensionGrantValidationContext context)
    {
        string? subjectToken = context.Request.Raw["subject_token"];
        if (string.IsNullOrEmpty(subjectToken) || context.Request.Raw["subject_token_type"] != AccessTokenType)
        {
            context.Result = new GrantValidationResult(
                TokenRequestErrors.InvalidRequest, "Send an access token as the subject_token.");
            return;
        }

        TokenValidationResult token = await tokenValidator.ValidateAccessTokenAsync(subjectToken);
        string? subjectId = token.IsError ? null : token.Claims.FirstOrDefault(claim => claim.Type == "sub")?.Value;
        if (subjectId is null)
        {
            context.Result = new GrantValidationResult(
                TokenRequestErrors.InvalidGrant, "The subject_token is not valid for a user.");
            return;
        }

        // Without this check, a client could get scopes that the user never gave to the first app.
        string[] requestedScopes = context.Request.Raw["scope"]?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];
        IEnumerable<string> grantedScopes = token.Claims.Where(claim => claim.Type == "scope").Select(claim => claim.Value);
        if (requestedScopes.Length == 0 || requestedScopes.Except(grantedScopes).Any())
        {
            context.Result = new GrantValidationResult(
                TokenRequestErrors.InvalidScope, "Ask for scopes that the subject_token has.");
            return;
        }

        context.Result = new GrantValidationResult(
            subjectId,
            GrantType,
            customResponse: new Dictionary<string, object> { ["issued_token_type"] = AccessTokenType });
    }
}
