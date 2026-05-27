using System.Security.Claims;

namespace DS.Foundation.Authentication
{
    public class UserHelper
    {
        ClaimsPrincipal principal;
        public UserHelper(ClaimsPrincipal principal)
        {
            this.principal = principal;
        }

        public int UserId => int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        public string Username => principal.FindFirstValue(ClaimTypes.Name) ?? "";
        public string Nickname => principal.FindFirstValue("Nickname") ?? "";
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

    }
}
