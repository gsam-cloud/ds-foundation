using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Authorizer
{
    public class WebApiOAuth2Authorizer : IWebApiAuthorizer
    {
        private class OAuth2Request
        {
            public string client_secret { get; set; } = "";
            public string grant_type { get; set; } = "password";
            public string client_id { get; set; } = "";
            public string username { get; set; } = "";
            public string password { get; set; } = "";
        }

        private class OAuth2Response
        {
            public string access_token { get; set; } = "";
            public int expires_in { get; set; } = 0;
            public string error { get; set; } = "";
            public string error_description { get; set; } = "";

        }

        private OAuth2WebApiConsumer<OAuth2Response> client { get; set; }
        private OAuth2Request request { get; set; }

        private WebApiConsumerContext context { get; set; }

        private string endpoint { get; set; }
        public WebApiOAuth2Authorizer(
            WebApiConsumerContext context,
            string endpoint,
            string client_id,
            string client_secret)
        {
            this.context = context;
            this.client = new OAuth2WebApiConsumer<OAuth2Response>(context);
            this.endpoint = endpoint;
            this.request = new OAuth2Request();
            this.request.client_id = client_id;
            this.request.client_secret = client_secret;
        }

        public WebApiAuthData Authorize(string username, string password)
        {
            request.username = username;
            request.password = password;
            request.grant_type = "password";

            var form = new Dictionary<string, string>();

            form.Add("client_secret", request.client_secret);
            form.Add("grant_type", request.grant_type);
            form.Add("client_id", request.client_id);
            form.Add("username", request.username);
            form.Add("password", request.password);


            var response = client.SendAsJson(endpoint, "POST", form);
            if (string.IsNullOrEmpty(response.error))
            {
                return new WebApiAuthData() { AccessToken = response.access_token };
            }

            return new WebApiAuthData();
        }

    }

    public class OAuth2WebApiConsumer<T> : WebApiConsumer<T>
    {
        public OAuth2WebApiConsumer(WebApiConsumerContext context) : base(context)
        {
        }

        public override T SendAsJson(string endpoint, string method = "GET", object body = null!)
        {
            return base.SendAsJson(endpoint, method, body);
        }
        protected override void SetContent(HttpRequestMessage httpRequest, object param, string content_type)
        {
            var form = (Dictionary<string, string>)param;
            httpRequest.Content = new FormUrlEncodedContent(form);
        }

    }
}
