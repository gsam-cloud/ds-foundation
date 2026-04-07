using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Http
{
    public class SmartHttpClient : HttpClient, IHttpClient
    {
        public SmartHttpClient() { }

        public HttpResponseMessage Send(HttpRequestMessage request)
        {
            return SendAsync(request, CancellationToken.None).GetAwaiter().GetResult();
        }

        public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return base.SendAsync(request, cancellationToken);
        }
    }
}
