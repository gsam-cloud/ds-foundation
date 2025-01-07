
using DS.Foundation.WebApi.Auth;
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

            if (this.context.Authorization != null)
            {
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
            if (this.context.Authorization.Type.ToUpperInvariant() == "BEARER")
            {
                request.Headers.Add("Authorization", "Bearer " + this.context.Authorization.AccessToken);
            }
            else
            {
                request.Headers.Add(this.context.Authorization.Key, this.context.Authorization.AccessToken);
            }
        }
        protected virtual void SetContent(HttpRequestMessage httpRequest, object data, string mediaType)
        {
            var json = JsonSerializer.Serialize(data);
            httpRequest.Content = new StringContent(json, System.Text.Encoding.UTF8, mediaType);
        }
    }
}
