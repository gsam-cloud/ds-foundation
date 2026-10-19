using DS.Foundation.WebApi.Auth;
using System;
using System.Threading;

namespace DS.Foundation.WebApi.Security
{
    /// <summary>
    /// Obtains and renews access tokens from <see cref="WebApiAuthentication"/> credentials.
    /// </summary>
    internal static class AuthorizationRenewal
    {
        /// <summary>
        /// Tokens are renewed this long before they expire, so a request does not reach the server with an expired token.
        /// </summary>
        internal static readonly TimeSpan ExpirationMargin = TimeSpan.FromSeconds(30);

        private static readonly AsyncLocal<bool> authorizing = new AsyncLocal<bool>();

        internal static bool NeedsRenewal(WebApiAuthorization authorization, TimeProvider timeProvider)
        {
            return authorization == null
                || (authorization.ExpiresAt.HasValue && timeProvider.GetUtcNow() >= authorization.ExpiresAt.Value - ExpirationMargin);
        }

        /// <summary>
        /// Returns a new authorization, or <c>null</c> when the authorizer returns no access token or when called
        /// while another authorization is in progress on the same flow (an authorizer that shares the consumer's context).
        /// </summary>
        internal static WebApiAuthorization Authorize(IWebApiAuthorizer authorizer, WebApiAuthentication authentication, string key)
        {
            if (authorizing.Value)
            {
                return null;
            }

            if (authorizer == null)
            {
                throw new InvalidOperationException("The context has authentication credentials but no Authorizer.");
            }

            WebApiAuthData authData;
            authorizing.Value = true;
            try
            {
                authData = authorizer.Authorize(authentication.Username, authentication.Password);
            }
            finally
            {
                authorizing.Value = false;
            }

            if (authData == null || string.IsNullOrEmpty(authData.AccessToken))
            {
                return null;
            }

            return new WebApiAuthorization
            {
                Key = key,
                Type = "Bearer",
                AccessToken = authData.AccessToken,
                RefreshToken = authData.RefreshToken,
                ExpiresAt = authData.ExpiresAt
            };
        }
    }
}
