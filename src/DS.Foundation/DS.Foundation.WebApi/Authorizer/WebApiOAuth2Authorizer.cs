using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Consumer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Authorizer
{
    public class WebApiOAuth2Authorizer : IWebApiAuthorizer
    {
        private class OAuth2Response
        {
            public string access_token { get; set; } = "";
            public string refresh_token { get; set; } = "";
            public int expires_in { get; set; } = 0;
            public string error { get; set; } = "";
            public string error_description { get; set; } = "";

        }

        private readonly OAuth2WebApiConsumer<OAuth2Response> client;
        private readonly WebApiConsumerContext context;
        private readonly string endpoint;
        private readonly string clientId;
        private readonly string clientSecret;

        public WebApiOAuth2Authorizer(
            WebApiConsumerContext context,
            string endpoint,
            string client_id,
            string client_secret)
        {
            this.context = context;
            this.client = new OAuth2WebApiConsumer<OAuth2Response>(context);
            this.endpoint = endpoint;
            this.clientId = client_id;
            this.clientSecret = client_secret;
        }

        /// <summary>
        /// Requests a token with the OAuth2 password grant. Safe to call from several threads.
        /// </summary>
        /// <returns>
        /// The access and refresh tokens, with <see cref="WebApiAuthData.ExpiresAt"/> computed from <c>expires_in</c>;
        /// empty tokens when the server returns an error.
        /// </returns>
        public WebApiAuthData Authorize(string username, string password)
        {
            var form = new Dictionary<string, string>();

            form.Add("client_secret", clientSecret);
            form.Add("grant_type", "password");
            form.Add("client_id", clientId);
            form.Add("username", username);
            form.Add("password", password);

            var response = client.SendAsJson(endpoint, "POST", form);
            if (response != null && string.IsNullOrEmpty(response.error) && !string.IsNullOrEmpty(response.access_token))
            {
                return new WebApiAuthData()
                {
                    AccessToken = response.access_token,
                    RefreshToken = response.refresh_token ?? "",
                    ExpiresAt = response.expires_in > 0
                        ? context.TimeProvider.GetUtcNow().AddSeconds(response.expires_in)
                        : (DateTimeOffset?)null
                };
            }

            return new WebApiAuthData();
        }

    }

    public class OAuth2WebApiConsumer<T> : WebApiConsumer<T>
    {
        public OAuth2WebApiConsumer(WebApiConsumerContext context) : base(context)
        {
        }

        [Obsolete("Use SendAsJsonAsync.")]
        public override T SendAsJson(string endpoint, string method = "GET", object body = null)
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
