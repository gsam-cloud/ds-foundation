using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Clients
{
    public class WebApiLogger
    {
        public virtual void Information(WebApiLogEvent evento)
        {

        }

        public virtual void Error(WebApiLogEvent evento, Exception exception)
        {

        }
    }
}
