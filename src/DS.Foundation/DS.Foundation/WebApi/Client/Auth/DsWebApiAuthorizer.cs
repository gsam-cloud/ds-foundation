using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Auth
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
            req.AddParameter("username", this.context.Authentication.Username);
            req.AddParameter("password", this.context.Authentication.Password);
            req.AddParameter("grant_type", "password");
        }
        public virtual Dictionary<string, string> GetAuthData(string segment = "token")
        {
            if (AuthDataRegistry != null)
            {
                return AuthDataRegistry;
            } 

            this.AuthDataRegistry = this.InternalExecute(segment, RestSharp.Method.POST);

            return this.AuthDataRegistry;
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
