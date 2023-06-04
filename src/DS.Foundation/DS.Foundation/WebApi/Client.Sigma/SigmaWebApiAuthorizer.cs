using DS.Foundation.WebApi.Client.Auth;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Client.Sigma
{
    public class SigmaWebApiAuthorizer : IWebApiAuthorizer
    {
        WebApiAuthorization authorization;
        WebApiRequestFiller requestFiller;
        public SigmaWebApiAuthorizer(WebApiClientContext ctx)
        {
            this.authorization = new WebApiAuthorization()
            {
                Key = "X-Auth-Token",
                Type = "ApiKey",
                AccessToken = ctx.Authorization.AccessToken
            };

            this.requestFiller = new WebApiRequestFiller();
        }
        public void FillRequest(IRestRequest req)
        {
            this.requestFiller.Fill(req, authorization);
        }
    }
}
