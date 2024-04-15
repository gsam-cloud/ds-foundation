using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security
{
    public static class DsClaimTypes
    {
        public const string UserCode = "http://schemas.dinamosoftware.org/ws/2024/04/identity/claims/usercode";
        public const string TenantCode = "http://schemas.dinamosoftware.org/ws/2024/04/identity/claims/tenantcode";
        public const string Roles = "http://schemas.dinamosoftware.org/ws/2024/04/identity/claims/roles";
        public const string TokenVerificationCode = "http://schemas.dinamosoftware.org/ws/2024/04/identity/claims/tokenverificationcode";
        public const string TenantVerificationCode = "http://schemas.dinamosoftware.org/ws/2024/04/identity/claims/tenantverificationcode";
    }
}
