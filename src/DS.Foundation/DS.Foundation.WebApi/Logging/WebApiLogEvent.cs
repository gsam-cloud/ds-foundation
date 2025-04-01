using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Logging
{
    public class WebApiLogEvent
    {
        public string TenantCode { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public int CurrentLogLevel { get; set; }
        public string Username { get; set; } = "";
        public string BaseUrl { get; set; } = "";
        public string EndPoint { get; set; } = "";
        public int Duration { get; set; }
        public int HttpResponseStatusCode { get; set; }

        public string HttpRequestMethod { get; set; } = "";
        public string HttpRequestHeader { get; set; } = "";
        public string HttpResponseStatusDescription { get; set; } = "";
        public string HttpResponseHeader { get; set; } = "";

        public string HttpRequestBody { get; set; } = "";
        public long HttpRequestBodySize { get; set; }
        public string HttpResponseBody { get; set; } = "";
        public long HttpResponseBodySize { get; set; }
    }
}
