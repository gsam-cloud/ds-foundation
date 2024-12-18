using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Logging
{
    public class WebApiLogEvent
    {
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public int CurrentLogLevel { get; set; }

        //atributos que se registran en nivel 1
        public string Usuario { get; set; } = "";
        public string Extremo { get; set; } = "";
        public int HttpResponseStatusCode { get; set; }
        public int Duration { get; set; }

        //atributos que se registran en nivel 2
        public string Url { get; set; } = "";
        public string HttpRequestMethod { get; set; } = "";
        public string HttpRequestHeader { get; set; } = "";
        public string HttpResponseStatusDescription { get; set; } = "";
        public string HttpResponseHeader { get; set; } = "";

        //atributos que se registran en nivel 3
        public string HttpRequestBody { get; set; } = "";
        public long HttpRequestBodySize { get; set; }
        public string HttpResponseBody { get; set; } = "";
        public long HttpResponseBodySize { get; set; }
    }
}
