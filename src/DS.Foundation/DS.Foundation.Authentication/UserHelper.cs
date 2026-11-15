using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace DS.Foundation.Authentication
{
    public class UserHelper
    {
        private readonly ClaimsPrincipal principal;

        public UserHelper(ClaimsPrincipal principal)
        {
            this.principal = principal;
        }

        public Guid UserId => UserTokenMapper.ParseUserIdFromClaim(GetClaimValue(ClaimTypes.NameIdentifier));
        public string Username => GetClaimValue(ClaimTypes.Name) ?? "";
        public string Nickname => GetClaimValue("Nickname") ?? "";
        /// <summary>
        /// Gets the general roles, one per <see cref="ClaimTypes.Role"/> claim. Values containing '|'
        /// (format used before 8.4.0) are split. Roles are trimmed and deduplicated (case-insensitive).
        /// </summary>
        public List<string> Roles => UserToken.ParseRoleClaimValues(principal.FindAll(ClaimTypes.Role).Select(r => r.Value));
        /// <summary>
        /// Gets the roles grouped by application, read from the ApplicationRoles claims. Empty when the claim is missing.
        /// </summary>
        /// <exception cref="System.Text.Json.JsonException">An ApplicationRoles claim is not valid JSON.</exception>
        public List<UserApplicationRole> ApplicationRoles
        {
            get
            {
                var token = new UserToken();
                token.SetApplicationRoles(principal.FindAll(UserTokenMapper.ApplicationRolesClaimType).Select(c => c.Value));
                return token.ApplicationRoles;
            }
        }

        /// <summary>
        /// Gets the roles the user has in the given application (application code compared case-insensitively).
        /// </summary>
        /// <param name="applicationCode">Application code, for example "CRM".</param>
        /// <returns>The roles in that application, or an empty list.</returns>
        public List<string> GetApplicationRoles(string applicationCode)
        {
            return ApplicationRoles
                .Where(x => string.Equals(x.ApplicationCode, applicationCode, StringComparison.OrdinalIgnoreCase))
                .SelectMany(x => x.Roles)
                .ToList();
        }

        public bool IsInRole(string role) => principal.IsInRole(role);

        public bool IsInRoles(params string[] roles)
        {
            foreach (var role in roles)
            {
                if (IsInRole(role)) { return true; }
            }
            return false;
        }

        private string GetClaimValue(string claimType)
        {
            return principal.FindFirst(claimType)?.Value;
        }
    }
}
