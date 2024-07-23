
using DS.Foundation.WebApi.Auth;

namespace DS.Foundation.WebApi.Consumer
{
    /// <summary>
    /// WebApiConsumer es una clase especializada en consumir endpoints utilizando la clase HttpClient de .Net
    /// No utiliza ninguna libreria (en contraposición con WebApiClient que usa RestSharp)
    /// No realiza deserialización de los datos recibidos, en caso de ser necesario se deberá implementar en una subclase.
    /// 
    /// TODO: que un solo objeto httpclient mantenga abierta la conexión a en endpoint (https enhancement) para ser utilizado en varias interacciónes de datos
    /// 
    /// </summary>
    /// <see cref="https://learn.microsoft.com/es-es/dotnet/fundamentals/runtime-libraries/system-net-http-httpclient"/>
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

            //seguiente hipotetico paso: deserializar la respuesta con JsonSerializer.Deserialize()
            //evento before
            //do
            //event after


            this.context.BagContainer.Add(segment, response);

            return response;
        }
    }
}
