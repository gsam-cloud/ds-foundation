using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DS.Foundation.WebApi.Log;

namespace DS.Foundation.WebApi.Logging.Loggers
{
    public class MemoryWebApiLogger : IWebApiLogger
    {
        private Dictionary<long, WebApiLogEvent> _logEvents = new Dictionary<long, WebApiLogEvent>();
        private Dictionary<long, Exception> _exceptions = new Dictionary<long, Exception>();
        public virtual void Information(WebApiLogEvent evento)
        {
            this._logEvents.Add(DateTime.Now.Ticks, evento);
        }

        public virtual void Error(WebApiLogEvent evento, Exception exception)
        {
            var ticks = DateTime.Now.Ticks;
            this._logEvents.Add(ticks, evento);
            this._exceptions.Add(ticks, exception);
        }
    }
}
