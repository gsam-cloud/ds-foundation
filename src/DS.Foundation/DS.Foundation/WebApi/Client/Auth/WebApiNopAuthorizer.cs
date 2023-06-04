using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Auth
{

    /// <summary>
    /// No Operation for WebApiAuthorizer
    /// </summary>
    public class WebApiNopAuthorizer : IWebApiAuthorizer
    {
        public void FillRequest(IRestRequest req)
        {
            
        }
    }
}
