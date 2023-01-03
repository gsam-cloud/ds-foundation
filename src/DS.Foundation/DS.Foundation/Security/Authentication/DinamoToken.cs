using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Security.Authentication
{
    public class DinamoToken
    {
        public string UserCode { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public bool Authenticated { get; set; } = false;
        public string VerificationCode { get; set; } = string.Empty;
        public bool Verified { get; set; } = false;
    }
}
