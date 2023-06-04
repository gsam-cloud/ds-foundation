using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Log
{
    public class WebApiWarningMessage : WebApiMessage
    {
        public WebApiWarningMessage(string layer, Exception ex, string endpoint) : base(ex)
        {
            Layer = layer;
            Level = "Warning";
            Endpoint = endpoint;
        }
    }
}
