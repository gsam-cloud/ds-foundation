using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Http
{
    public class SimpleHttpClient : HttpClient, IHttpClient
    {
        public SimpleHttpClient(int timeout)
        {
            this.Timeout = TimeSpan.FromSeconds(timeout);
        }

        public HttpResponseMessage Send(HttpRequestMessage request)
        {
            return SendAsync(request, System.Threading.CancellationToken.None).GetAwaiter().GetResult();
        }
    }
}
