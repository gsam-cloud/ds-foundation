using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Clients
{
    public class WebApiErrorMessage : WebApiMessage
    {
        public WebApiErrorMessage(string layer, Exception ex, string endpoint) : base(ex)
        {
            Layer = layer;
            Level = "Error";
            Endpoint = endpoint;
        }
    }
}
