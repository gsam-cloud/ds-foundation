
using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Log;

namespace DS.Foundation.WebApi.Consumer
{
    public class WebApiConsumerContext
    {
        public string ApiName { get; set; }
        public string BaseUrl { get; set; }
        public int ClientTimeOut { get; set; }
        public WebApiAuthentication Authentication { get; set; } = new WebApiAuthentication();
        public WebApiAuthorization Authorization { get; set; } = new WebApiAuthorization();
        public WebApiLogger Logger { get; set; }
        public int LogLevel { get; set; }
        public Dictionary<string, object> BagContainer { get; set; } = new Dictionary<string, object>();
        public List<WebApiStatistic> WebApiStatistics { get; set; } = new List<WebApiStatistic>();
        public List<WebApiMessage> WebApiMessages { get; set; } = new List<WebApiMessage>();

    }
}
