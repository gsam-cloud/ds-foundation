using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Auth
{
    public class WebApiAuthorizer : WebApiIntegrator<Dictionary<string, string>>, IWebApiAuthorizationClient
    {
        Dictionary<string, string> AuthDataRegistry;
        public WebApiAuthorizer(WebApiIntegratorContext context) : base(context)
        {
        }

        protected override void DoBeforeExecute(IRestRequest req)
        {
            req.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            req.AddParameter("username", this.context.Authentication.Username);
            req.AddParameter("password", this.context.Authentication.Password);
            req.AddParameter("grant_type", "password");
        }
        public Dictionary<string, string> GetAuthData()
        {
            if (AuthDataRegistry != null)
            {
                return AuthDataRegistry;
            } 

            this.AuthDataRegistry = this.InternalExecute("token", RestSharp.Method.POST);

            return this.AuthDataRegistry;
        }

        public void FillRequest(IRestRequest req)
        {
            var registry = GetAuthData();


            req.AddHeader(
                "Authorization",
                string.Format("{0} {1}", "Bearer", registry["access_token"]));
        }
    }
}
