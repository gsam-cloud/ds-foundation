using DS.Foundation.WebApi.Client;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Auth
{

    /// <summary>
    /// 
    /// </summary>
    public class DsWebApiAuthorizer : WebApiClient<Dictionary<string, string>>, IWebApiAuthorizer
    {
        Dictionary<string, string> AuthDataRegistry;
        public DsWebApiAuthorizer(WebApiClientContext context) : base(context)
        {
        }

        protected override void DoBeforeExecute(IRestRequest req)
        {
            req.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            req.AddParameter("username", context.Authentication.Username);
            req.AddParameter("password", context.Authentication.Password);
            req.AddParameter("grant_type", "password");
        }
        public virtual Dictionary<string, string> GetAuthData(string segment = "token")
        {
            if (AuthDataRegistry != null)
            {
                return AuthDataRegistry;
            }

            AuthDataRegistry = InternalExecute(segment, Method.POST);

            return AuthDataRegistry;
        }

        public virtual void FillRequest(IRestRequest req)
        {
            var registry = GetAuthData();


            req.AddHeader(
                "Authorization",
                string.Format("{0} {1}", "Bearer", registry["access_token"]));
        }
    }
}
