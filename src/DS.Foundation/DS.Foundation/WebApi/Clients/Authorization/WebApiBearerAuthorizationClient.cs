using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Clients.Authorization
{
    public abstract class WebApiBearerAuthorizationClient : WebApiAuthorizationClient<WebApiBearerAuthorization>
    {
        string segment;
        string username;
        string password;
        public WebApiBearerAuthorizationClient(
            WebApiIntegratorContext context, 
            string segment,
            string username, 
            string password) : base(context)
        {
            this.segment = segment;
            this.username = username;
            this.password = password;
        }

        public WebApiBearerAuthorization Get()
        {
            var response = this.InternalExecute(segment, RestSharp.Method.POST);
            return response.Data.First();
        }

        protected override void DoBeforeExecute(IRestRequest req)
        {
            req.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            req.AddParameter("username", this.username);
            req.AddParameter("password", this.password);
            req.AddParameter("grant_type", "password");

            base.DoBeforeExecute(req);
        }
    }

    public class WebApiBearerAuthorization
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
        public string refresh_token { get; set; }
        public string issued { get; set; }
        public string expires { get; set; }
        public string refreshexpires { get; set; }
    }

}
