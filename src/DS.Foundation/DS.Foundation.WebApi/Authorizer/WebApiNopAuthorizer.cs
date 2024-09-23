using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Auth
{
    public class WebApiNopAuthorizer : IWebApiAuthorizer
    {
        public WebApiAuthData Authorize(string username, string password)
        {
            return new WebApiAuthData();
        }
    }
}
