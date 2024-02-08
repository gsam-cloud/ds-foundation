
using DS.Foundation.WebApi.Auth;

namespace DS.Foundation.WebApi.Consumer
{
    public class WebApiConsumer
    {
        protected WebApiConsumerContext context;
        protected IWebApiAuthorizer authorizer;

        public WebApiConsumer(WebApiConsumerContext context)
        {
            this.context = context;
            this.authorizer = new WebApiNopAuthorizer();
        }

        public WebApiConsumer(WebApiConsumerContext context, IWebApiAuthorizer authorizer)
        {
            this.context = context;
            this.authorizer = authorizer;
        }

        public System.Net.HttpStatusCode Execute(string segment, string method)
        {
            var response = this.InternalExecute(segment, method);
            return response.StatusCode;
        }

        protected HttpResponseMessage InternalExecute(
            string segment, 
            string method, 
            string? body = null, 
            string? mediaType = "application/json")
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(
                new HttpMethod(method),
                string.Format("{0}{1}", this.context.BaseUrl, segment));

            if (!string.IsNullOrEmpty(body))
            {
                var content = new StringContent(body, null, mediaType);
                request.Content = content;
            }
            
            var response = client.Send(request);

            this.context.BagContainer.Add(segment, response);

            return response;
        }
    }
}
