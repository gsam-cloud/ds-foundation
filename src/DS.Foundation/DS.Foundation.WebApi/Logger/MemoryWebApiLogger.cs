using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DS.Foundation.WebApi.Logging;

namespace DS.Foundation.WebApi.Logger
{
    /// <summary>
    /// Keeps log events in memory. Safe to use from several threads.
    /// </summary>
    public class MemoryWebApiLogger : IWebApiLogger
    {
        private readonly object _sync = new object();
        private long _sequence;
        private Dictionary<long, WebApiLogEvent> _logEvents = new Dictionary<long, WebApiLogEvent>();
        private Dictionary<long, Exception> _exceptions = new Dictionary<long, Exception>();
        public virtual void Information(WebApiLogEvent evento)
        {
            lock (_sync)
            {
                _logEvents.Add(++_sequence, evento);
            }
        }

        public virtual void Error(WebApiLogEvent evento, Exception exception)
        {
            lock (_sync)
            {
                var key = ++_sequence;
                _logEvents.Add(key, evento);
                _exceptions.Add(key, exception);
            }
        }
    }
}
