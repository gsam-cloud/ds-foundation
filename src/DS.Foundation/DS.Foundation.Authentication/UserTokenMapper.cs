using Microsoft.IdentityModel.JsonWebTokens;
using System;
using System.Linq;
using System.Security.Claims;

namespace DS.Foundation.Authentication
{
    public static class UserTokenMapper
    {
        internal const string ApplicationRolesClaimType = "ApplicationRoles";

        public static UserToken FromClaimsPrincipal(ClaimsPrincipal principal)
        {
            if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
            {
                return null;
            }

            var userToken = new UserToken();
            var nameIdentifier = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
            userToken.UserId = Convert.ToInt64(nameIdentifier);
            userToken.UserCode = nameIdentifier;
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

            var nameIdentifier = GetClaimValue(token, ClaimTypes.NameIdentifier) ?? "0";
            var userToken = new UserToken
            {
                UserId = Convert.ToInt64(nameIdentifier),
                UserCode = nameIdentifier,
                Username = GetClaimValue(token, ClaimTypes.Name) ?? "",
                TenantCode = GetClaimValue(token, ClaimTypes.GroupSid) ?? "",
            };

            userToken.SetRoles(token.Claims.Where(claim => claim.Type == ClaimTypes.Role).Select(claim => claim.Value));
            userToken.SetApplicationRoles(token.Claims.Where(claim => claim.Type == ApplicationRolesClaimType).Select(claim => claim.Value));
            return userToken;
        }

        private static string GetClaimValue(JsonWebToken token, string claimType)
        {
            return token.TryGetClaim(claimType, out var claim) ? claim.Value : null;
        }
    }
}
