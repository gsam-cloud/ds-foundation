using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security
{
    public class DsToken
    {
        public string UserCode { get; set; } = string.Empty;
        public string TenantCode { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>(0);
        public string TokenVerificationCode { get; set; } = string.Empty;
        public string TenantVerificationCode { get; set; } = string.Empty;

    }
}
