
using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Logging;
using DS.Foundation.WebApi.Security;
using System.Net.Mime;
using System.Text.Json;
using System.Threading;

namespace DS.Foundation.WebApi.Consumer
{
    public class WebApiConsumer : WebApiConsumerBase
    {
        public WebApiConsumer(WebApiConsumerContext context) : base(context)
        {
        }
    }
}
