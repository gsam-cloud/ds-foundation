using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Http
{
    public class SimpleHttpClient : HttpClient, IHttpClient
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeout">timeout in seconds</param>
        public SimpleHttpClient(int timeout = 360)
        {
            this.Timeout = TimeSpan.FromSeconds(timeout);
        }

    }
}
