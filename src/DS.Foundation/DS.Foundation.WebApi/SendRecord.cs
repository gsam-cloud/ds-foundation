using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi
{
    public class SendRecord
    {
        public string Key { get; set; } = "";
        public HttpRequestMessage HttRequest { get; set; } = null;
        public HttpResponseMessage HttpResponse { get; set; } = null;
    }
}
