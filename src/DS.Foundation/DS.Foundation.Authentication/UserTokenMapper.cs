using Microsoft.IdentityModel.JsonWebTokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;

namespace DS.Foundation.Authentication
{
    public static class UserTokenMapper
    {
        /// <summary>
        /// Claim type of the roles grouped by application. Each claim holds the JSON of one
        /// <see cref="UserApplicationRole"/> (for example <c>{"A":"CRM","R":["ventas"]}</c>) with value type
        /// <see cref="JsonClaimValueTypes.Json"/>. Use <see cref="ToClaims"/> instead of writing these claims by hand.
        /// </summary>
        public const string ApplicationRolesClaimType = "ApplicationRoles";

        public static UserToken FromClaimsPrincipal(ClaimsPrincipal principal)
        {
            if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
            {
                return null;
            }

            var userToken = new UserToken();
            var nameIdentifier = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            userToken.UserId = ParseUserIdFromClaim(nameIdentifier);
            userToken.UserCode = userToken.UserId == Guid.Empty ? "" : userToken.UserId.ToString("D");
            userToken.Username = principal.FindFirst(ClaimTypes.Name)?.Value ?? "";
            userToken.TenantCode = principal.FindFirst(ClaimTypes.GroupSid)?.Value ?? "";
            userToken.SetRoles(principal.FindAll(ClaimTypes.Role).Select(claim => claim.Value));
            userToken.SetApplicationRoles(principal.FindAll(ApplicationRolesClaimType).Select(claim => claim.Value));

            return userToken;
        }

        public static UserToken FromJsonWebToken(JsonWebToken token)
        {
            if (token == null)
            {
                return null;
            }

            var nameIdentifier = GetClaimValue(token, ClaimTypes.NameIdentifier);
            var userId = ParseUserIdFromClaim(nameIdentifier);
            var userToken = new UserToken
            {
                UserId = userId,
                UserCode = userId == Guid.Empty ? "" : userId.ToString("D"),
                Username = GetClaimValue(token, ClaimTypes.Name) ?? "",
                TenantCode = GetClaimValue(token, ClaimTypes.GroupSid) ?? "",
            };

            userToken.SetRoles(token.Claims.Where(claim => claim.Type == ClaimTypes.Role).Select(claim => claim.Value));
            userToken.SetApplicationRoles(token.Claims.Where(claim => claim.Type == ApplicationRolesClaimType).Select(claim => claim.Value));
            return userToken;
        }

        /// <summary>
        /// Converts <paramref name="token"/> into the claims written by <c>JsonWebTokenService.CreateJwtFromToken</c>, so an
        /// identity built from them (for example an authentication cookie) reads the same through
        /// <see cref="FromClaimsPrincipal"/> and <see cref="UserHelper"/> as the JWT.
        /// </summary>
        /// <remarks>
        /// The claims, in order:
        /// <list type="bullet">
        /// <item><see cref="ClaimTypes.NameIdentifier"/> (<see cref="UserToken.UserId"/>), <see cref="ClaimTypes.Name"/>
        /// (<see cref="UserToken.Username"/>) and <see cref="ClaimTypes.GroupSid"/> (<see cref="UserToken.TenantCode"/>);
        /// a null value is written as an empty string.</item>
        /// <item>One <see cref="ClaimTypes.Role"/> per general role: trimmed, without blanks or duplicates
        /// (case-insensitive); values containing '|' are split.</item>
        /// <item>One <see cref="ApplicationRolesClaimType"/> claim per non-null entry of <see cref="UserToken.ApplicationRoles"/>,
        /// with its JSON and value type <see cref="JsonClaimValueTypes.Json"/>. Entries are not merged here; readers merge
        /// them by application code (case-insensitive).</item>
        /// </list>
        /// <see cref="UserToken.UserCode"/> is not written: readers take it from <see cref="UserToken.UserId"/>.
        /// Null <see cref="UserToken.Roles"/> or <see cref="UserToken.ApplicationRoles"/> produce no claims of that type.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="token"/> is null.</exception>
        public static IReadOnlyList<Claim> ToClaims(UserToken token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, token.UserId == Guid.Empty ? "" : token.UserId.ToString("D")),
                new Claim(ClaimTypes.Name, token.Username ?? ""),
                new Claim(ClaimTypes.GroupSid, token.TenantCode ?? ""),
            };

            if (token.Roles != null)
            {
                claims.AddRange(UserToken.ParseRoleClaimValues(token.Roles).Select(role => new Claim(ClaimTypes.Role, role)));
            }

            if (token.ApplicationRoles != null)
            {
                claims.AddRange(token.ApplicationRoles
                    .Where(applicationRole => applicationRole != null)
                    .Select(applicationRole => new Claim(
                        ApplicationRolesClaimType,
                        JsonSerializer.Serialize(applicationRole),
                        JsonClaimValueTypes.Json)));
            }

            return claims;
        }

        /// <summary>
        /// Builds an authenticated <see cref="ClaimsPrincipal"/> from <see cref="ToClaims"/>, for example to call
        /// <c>HttpContext.SignInAsync</c> with a cookie scheme after validating the JWT.
        /// <see cref="ClaimsPrincipal.IsInRole"/> uses the <see cref="ClaimTypes.Role"/> claims and
        /// <c>Identity.Name</c> returns <see cref="UserToken.Username"/>.
        /// </summary>
        /// <param name="token">The user to convert.</param>
        /// <param name="authenticationType">
        /// The authentication type of the identity, usually the cookie scheme name. Required: an identity without it
        /// is not authenticated and <see cref="FromClaimsPrincipal"/> returns null.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="token"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="authenticationType"/> is null or blank.</exception>
        public static ClaimsPrincipal ToClaimsPrincipal(UserToken token, string authenticationType)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            if (string.IsNullOrWhiteSpace(authenticationType))
            {
                throw new ArgumentException("The authentication type is required.", nameof(authenticationType));
            }

            return new ClaimsPrincipal(new ClaimsIdentity(ToClaims(token), authenticationType, ClaimTypes.Name, ClaimTypes.Role));
        }

        /// <summary>
        /// Parses <see cref="ClaimTypes.NameIdentifier"/> into <see cref="UserToken.UserId"/>.
        /// </summary>
        public static Guid ParseUserIdFromClaim(string nameIdentifier)
        {
            if (string.IsNullOrWhiteSpace(nameIdentifier))
            {
                return Guid.Empty;
            }

            if (Guid.TryParse(nameIdentifier, out var userId))
            {
                return userId;
            }

            return Guid.Empty;
        }

        private static string GetClaimValue(JsonWebToken token, string claimType)
        {
            return token.TryGetClaim(claimType, out var claim) ? claim.Value : null;
        }
    }
}
