using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Http
{
    public interface IHttpClient
    {
        [Obsolete("Use SendAsync. Synchronous Send blocks the thread and can deadlock when a SynchronizationContext is present.")]
        HttpResponseMessage Send(HttpRequestMessage request);
        Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken);
        TimeSpan Timeout { get; set; }
    }
}
