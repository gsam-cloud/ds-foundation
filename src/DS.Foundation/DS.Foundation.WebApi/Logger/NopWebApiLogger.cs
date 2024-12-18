using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DS.Foundation.WebApi.Logging;

namespace DS.Foundation.WebApi.Logger
{
    public class NopWebApiLogger : IWebApiLogger
    {
        public virtual void Information(WebApiLogEvent evento)
        {

        }

        public virtual void Error(WebApiLogEvent evento, Exception exception)
        {

        }
    }
}
