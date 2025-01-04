using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Consumer
{
    public class WebApiRequest
    {
        public WebApiRequest() { }
        public WebApiRequest(string segment) { this.Segment = segment; }
        public WebApiRequest(string segment, string method) 
        { 
            this.Segment = segment;
            this.Method = method;
        }

        public WebApiRequest(string segment, string method, object data)
        {
            this.Segment = segment;
            this.Method = method;
            this.Data = data;
        }

        public string Segment { get; set; } = "";
        public string Method { get; set; } = "GET";
        public object Data { get; set; } = null!;
        public string MediaType { get; set; } = "application/json";
    }
}
