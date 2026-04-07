using DS.Foundation.WebApi.Logging;
using DS.Foundation.WebApi.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Consumer
{
    /// <summary>
    /// WebApiConsumer es una clase especializada en consumir endpoints utilizando la interfaz IHttpClient
    /// </summary>
    /// <remarks>
    /// No realiza serializacion de los datos a enviar, en caso de ser necesario se deberá implementar en una subclase.
    /// No realiza deserialización de los datos recibidos, en caso de ser necesario se deberá implementar en una subclase.
    /// 
    /// </remarks>
    /// <see cref="https://learn.microsoft.com/es-es/dotnet/fundamentals/runtime-libraries/system-net-http-httpclient"/>
    public class WebApiConsumerBase
    {
        protected WebApiConsumerContext context;

        public WebApiConsumerBase(WebApiConsumerContext context)
        {
            this.context = context;
        }

        public HttpResponseMessage Send(WebApiRequest request)
        {
            return SendAsync(request, CancellationToken.None).GetAwaiter().GetResult();
        }
        public async Task<HttpResponseMessage> SendAsync(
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
                authorization.Key = "Authorization";
                authorization.Type = "Bearer";
                authorization.AccessToken = authData.AccessToken;
                authorization.RefreshToken = authData.RefreshToken;
                this.context.BagContainer["Authorization"] = authorization;

                FillAuthorization(httpRequest);
            }

            SetContent(httpRequest, request.Data, request.MediaType);

            var evento = new WebApiLogEvent();
            HttpResponseMessage httpResponse = null;
            try
            {
                evento.BaseUrl = this.context.BaseUrl;
                evento.TenantCode =
                    this.context.Parameters.ContainsKey("TENANT-CODE") ?
                    this.context.Parameters["TENANT-CODE"] : "";
                evento.EndPoint = request.Segment;
                evento.HttpRequestMethod = request.Method.ToString();
                evento.HttpRequestHeader = httpRequest.Headers.ToString();
                if (httpRequest.Content != null)
                {
                    evento.HttpRequestBody = await httpRequest.Content.ReadAsStringAsync().ConfigureAwait(false);
                }

                //envio de la peticion al cliente
                httpResponse = await this.context.Client.SendAsync(httpRequest, cancellation).ConfigureAwait(false);

                var content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                evento.HttpResponseBody = content;
                evento.HttpResponseHeader = httpResponse.Headers.ToString();
                evento.HttpResponseStatusCode = (int)httpResponse.StatusCode;
                evento.HttpResponseStatusDescription = httpResponse.StatusCode.ToString();

                this.context.Logger.Information(evento);

                if (this.context.KeepSendRecords)
                {
                    var id = this.context.GetNextSendId();
                    var record = new SendRecord() { Key = $"SR-{id}" };
                    record.HttRequest = httpRequest;
                    record.HttpResponse = httpResponse;

                    this.context.BagContainer.Add(record.Key, record);
                }
            }
            catch (Exception ex)
            {
                this.context.Logger.Error(evento, ex);
                throw;
            }
            return httpResponse;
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
            var content = "";
            if (data != null)
            {
                content = JsonSerializer.Serialize(data);
            }
            httpRequest.Content = new StringContent(content, System.Text.Encoding.UTF8, mediaType);
        }

        public SendRecord GetLastSendRecord()
        {
            var items = this.context.BagContainer.Where(x => x.Key.StartsWith("SR")).ToList();
            if (items.Count() == 0)
            {
                return null;
            }
            else
            {
                return (SendRecord)items.Last().Value;
            }
        }
    }
}
