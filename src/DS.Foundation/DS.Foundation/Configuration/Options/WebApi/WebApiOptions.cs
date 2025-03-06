using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options.WebApi
{
    public class WebApiOptions
    {
        public string BaseUrl { get; set; } = "";
        public string AuthType { get; set; } = "";
        public string AuthKey { get; set; } = "";
        public string AuthValue { get; set; } = "";
        public string AuthUsername { get; set; } = "";
        public string AuthPassword { get; set; } = "";
    }
}
