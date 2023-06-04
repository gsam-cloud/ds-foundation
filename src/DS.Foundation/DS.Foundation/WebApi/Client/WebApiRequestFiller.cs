using DS.Foundation.WebApi.Client.Auth;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client
{
    /// <summary>
    /// Sabe como rellenar los request para autorizar el acceso a las webapis
    /// </summary>
    public class WebApiRequestFiller
    {
        public void Fill(IRestRequest req, WebApiAuthorization auth)
        {
            if (string.Compare(auth.Type, "ApiKey", StringComparison.OrdinalIgnoreCase) == 0)
            {
                req.AddHeader(auth.Key, auth.AccessToken);
            }
            else if (string.Compare(auth.Type, "Bearer", StringComparison.OrdinalIgnoreCase) == 0)
            {
                req.AddHeader(
                    auth.Key,
                    string.Format("{0} {1}", "Bearer", auth.AccessToken));
            }
        }
    }
}
