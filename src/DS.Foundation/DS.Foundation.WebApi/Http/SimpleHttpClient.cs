using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Http
{
    public class SimpleHttpClient : HttpClient, IHttpClient
    {
        public SimpleHttpClient()
        {
            this.Timeout = TimeSpan.FromSeconds(360);
        }

    }
}
