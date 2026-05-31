using Microsoft.IdentityModel.JsonWebTokens;
using System;
using System.Linq;
using System.Security.Claims;

namespace DS.Foundation.Authentication
{
    public static class UserTokenMapper
    {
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
            SetRoles(userToken, principal);

            return userToken;
        }

        public static UserToken FromJsonWebToken(JsonWebToken token)
        {
            if (token == null)
            {
                return null;
            }

            var nameIdentifier = token.GetClaim(ClaimTypes.NameIdentifier)?.Value ?? "0";
            var userToken = new UserToken
            {
                UserId = Convert.ToInt64(nameIdentifier),
                UserCode = nameIdentifier,
                Username = token.GetClaim(ClaimTypes.Name)?.Value ?? "",
                TenantCode = token.GetClaim(ClaimTypes.GroupSid)?.Value ?? "",
            };

            userToken.SetRolesAsString(token.GetClaim(ClaimTypes.Role)?.Value ?? "");
            return userToken;
        }

        private static void SetRoles(UserToken userToken, ClaimsPrincipal principal)
        {
            var roleClaims = principal.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList();
            if (roleClaims.Count == 0)
            {
                return;
            }

            if (roleClaims.Count == 1 && roleClaims[0].Contains("|"))
            {
                userToken.SetRolesAsString(roleClaims[0]);
                return;
            }

            userToken.Roles = roleClaims;
        }
    }
}
