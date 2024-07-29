using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Auth
{
    public class WebApiNopAuthorizer : IWebApiAuthorizer
    {
        public string Authorize(string username, string password)
        {
            return "";
        }
    }
}
