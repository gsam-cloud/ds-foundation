using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options.DS
{
    public class DsIdentityOptions
    {
        public string SignInUrl { get; set; }  
        public string CookieName { get; set; }
        public int? CookieDomainDepth { get; set; }

    }
}
