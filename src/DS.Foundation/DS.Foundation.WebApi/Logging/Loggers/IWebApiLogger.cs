using DS.Foundation.WebApi.Log;

namespace DS.Foundation.WebApi.Logging.Loggers
{
    public interface IWebApiLogger
    {
        void Error(WebApiLogEvent evento, Exception exception);
        void Information(WebApiLogEvent evento);
    }
}