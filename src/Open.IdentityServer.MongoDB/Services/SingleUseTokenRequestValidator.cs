// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.

using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Open.IdentityServer.Models;
using Open.IdentityServer.MongoDB.Stores;
using Open.IdentityServer.Services;
using Open.IdentityServer.Stores;
using Open.IdentityServer.Validation;

namespace Open.IdentityServer.MongoDB.Services
{
    /// <summary>
    /// Lets only one of several simultaneous token requests use an authorization code or a one-time refresh token.
    /// </summary>
    internal sealed class SingleUseTokenRequestValidator : ITokenRequestValidator
    {
        private readonly ITokenRequestValidator _inner;
        private readonly IRefreshTokenStore _refreshTokenStore;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly TimeProvider _clock;
        private readonly ILogger<SingleUseTokenRequestValidator> _logger;

        public SingleUseTokenRequestValidator(
            ITokenRequestValidator inner,
            IRefreshTokenStore refreshTokenStore,
            IRefreshTokenService refreshTokenService,
            TimeProvider clock,
            ILogger<SingleUseTokenRequestValidator> logger)
        {
            _inner = inner;
            _refreshTokenStore = refreshTokenStore;
            _refreshTokenService = refreshTokenService;
            _clock = clock;
            _logger = logger;
        }

        public async Task<TokenRequestValidationResult> ValidateRequestAsync(
            NameValueCollection parameters,
            ClientSecretValidationResult clientValidationResult)
        {
            TokenRequestValidationResult result;

            try
            {
                result = await _inner.ValidateRequestAsync(parameters, clientValidationResult);
            }
            catch (GrantAlreadyUsedException)
            {
                ValidatedTokenRequest request = new ValidatedTokenRequest
                {
                    Raw = parameters,
                    GrantType = parameters.Get(OidcConstants.TokenRequest.GrantType)
                };
                request.SetClient(
                    clientValidationResult.Client,
                    clientValidationResult.Secret,
                    clientValidationResult.Confirmation);

                return AlreadyUsed(request);
            }

            if (result.IsError || !IsUnusedOneTimeToken(result.ValidatedRequest)) return result;

            return await TryConsumeAsync(result.ValidatedRequest) ? result : AlreadyUsed(result.ValidatedRequest);
        }

        private static bool IsUnusedOneTimeToken(ValidatedTokenRequest request)
        {
            return request.RefreshToken != null &&
                   !request.RefreshToken.ConsumedTime.HasValue &&
                   request.Client.RefreshTokenUsage == TokenUsage.OneTimeOnly;
        }

        /// <summary>
        /// Consumes the token here, because Open.IdentityServer does it while creating the response,
        /// when the request can no longer be refused with a protocol error.
        /// </summary>
        private async Task<bool> TryConsumeAsync(ValidatedTokenRequest request)
        {
            request.RefreshToken.ConsumedTime = _clock.GetUtcNow().UtcDateTime;

            try
            {
                await _refreshTokenStore.UpdateRefreshTokenAsync(request.RefreshTokenHandle, request.RefreshToken);
                return true;
            }
            catch (GrantAlreadyUsedException)
            {
                // The application's refresh token service may accept consumed tokens. Check that the token
                // reads as consumed, because a secondary MongoDB server can still return the unused one.
                TokenValidationResult consumed = await _refreshTokenService.ValidateRefreshTokenAsync(
                    request.RefreshTokenHandle,
                    request.Client);

                if (consumed.IsError || !consumed.RefreshToken.ConsumedTime.HasValue) return false;

                request.RefreshToken = consumed.RefreshToken;
                return true;
            }
        }

        private TokenRequestValidationResult AlreadyUsed(ValidatedTokenRequest request)
        {
            _logger.LogWarning(
                "Rejecting {grantType} request of client {clientId} because its grant has already been used",
                request.GrantType,
                request.ClientId);

            return new TokenRequestValidationResult(request, OidcConstants.TokenErrors.InvalidGrant);
        }
    }
}
