using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options
{
    public class SecurityOptions
    {
        public CookieOptions? Cookie { get; set; }
    }

    public class CookieOptions
    {
        public string? Name { get; set; }
    }
}
