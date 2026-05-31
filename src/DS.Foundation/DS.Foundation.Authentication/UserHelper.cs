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

        public int UserId => int.Parse(GetClaimValue(ClaimTypes.NameIdentifier) ?? "0");
        public string Username => GetClaimValue(ClaimTypes.Name) ?? "";
        public string Nickname => GetClaimValue("Nickname") ?? "";
        public List<string> Roles => principal.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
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
