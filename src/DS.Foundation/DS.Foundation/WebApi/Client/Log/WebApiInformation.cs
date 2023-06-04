using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Log
{
    public class WebApiInformation
    {
        public string Url { get; set; }
        public string RequestBody { get; set; }
        public string ResponseStatusCode { get; set; }
        public string ResponseBody { get; set; }
    }
}
