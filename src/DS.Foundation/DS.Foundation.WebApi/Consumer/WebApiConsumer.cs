
using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Security;
using System.Net.Mime;
using System.Text.Json;
using System.Threading;

namespace DS.Foundation.WebApi.Consumer
{
    /// <summary>
    /// WebApiConsumer es una clase especializada en consumir endpoints utilizando la interfaz IHttpClient
    /// </summary>
    /// <remarks>
    /// No realiza serializacion de los datos a enviar, en caso de ser necesario se deberá implementar en una subclase.
    /// No realiza deserialización de los datos recibidos, en caso de ser necesario se deberá implementar en una subclase.
    /// </remarks>
    /// <see cref="https://learn.microsoft.com/es-es/dotnet/fundamentals/runtime-libraries/system-net-http-httpclient"/>
    public class WebApiConsumer
    {
        protected WebApiConsumerContext context;

        public WebApiConsumer(WebApiConsumerContext context)
        {
            this.context = context;
        }

        public SendRecord Send(WebApiRequest request)
        {
            return this.SendAsync(request, new CancellationToken()).Result;
        }
        public async Task<SendRecord> SendAsync(
            WebApiRequest request,
            CancellationToken cancellation)
        {
            var httpRequest = new HttpRequestMessage(
                new HttpMethod(request.Method),
                string.Format("{0}{1}", this.context.BaseUrl, request.Segment));

            if (this.context.BagContainer.ContainsKey("Authorization"))
            {
                FillAuthorization(httpRequest);
            }
            else if (this.context.BagContainer.ContainsKey("Authentication"))
            {
                //1. una autenticacion
                var authentication = (WebApiAuthentication)this.context.BagContainer["Authentication"];
                //2. genera datos que sirven
                var authData = context.Authorizer.Authorize(authentication.Username, authentication.Password);
                //3. para una autorizacion
                var authorization = new WebApiAuthorization();
                //4. este es el punto de mayor confusion, el headerkey para la autorizacion se llama autenticacion.
                authorization.Key = "Authentication"; 
                authorization.Type = "Bearer";
                authorization.AccessToken = authData.AccessToken;
                authorization.RefreshToken = authData.RefreshToken;
                this.context.BagContainer["Authorization"] = authorization;

                FillAuthorization(httpRequest);
            }

            if (request.Data != null)
            {
                SetContent(httpRequest, request.Data, request.MediaType);
            }

            var httpResponse = await this.context.Client.SendAsync(httpRequest, cancellation);

            var id = this.context.GetNextSendId();
            var record = new SendRecord() { Key = $"SR-{id}" };
            record.HttRequest = httpRequest;
            record.HttpResponse = httpResponse;

            if (this.context.KeepSendRecords)
            {
                this.context.BagContainer.Add(record.Key, record);
            }

            return record;
        }

        protected virtual void FillAuthorization(HttpRequestMessage request)
        {
            var authorization = (WebApiAuthorization)this.context.BagContainer["Authorization"];

            if (authorization.Type.ToUpperInvariant() == "BEARER")
            {
                request.Headers.Add(authorization.Key, "Bearer " + authorization.AccessToken);
            }
            else
            {
                request.Headers.Add(authorization.Key, authorization.AccessToken);
            }
        }
        protected virtual void SetContent(HttpRequestMessage httpRequest, object data, string mediaType)
        {
            var json = JsonSerializer.Serialize(data);
            httpRequest.Content = new StringContent(json, System.Text.Encoding.UTF8, mediaType);
        }
    }
}
