using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Http
{
    public interface IHttpClient
    {
        public HttpResponseMessage Send(HttpRequestMessage request);
        public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken);
        public TimeSpan Timeout { get; set; }
    }
}
