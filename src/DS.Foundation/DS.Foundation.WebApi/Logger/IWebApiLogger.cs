using DS.Foundation.WebApi.Logging;
using System;

namespace DS.Foundation.WebApi.Logger
{
    public interface IWebApiLogger
    {
        void Error(WebApiLogEvent evento, Exception exception);
        void Information(WebApiLogEvent evento);
    }
}