using DS.Foundation.WebApi.Surface.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Consumer
{
    /// <summary>
    /// WebApiConsumer que tiene la capacidad de deserealizar el contenido de la respuesta en un objeto del tipo T
    /// </summary>
    /// <typeparam name="T">Tipo del objeto que resulta de la deserialización del contenido de la respuesta</typeparam>
    public class WebApiConsumer<T> : WebApiConsumer
    {
        public WebApiConsumer(WebApiConsumerContext context) : base(context)
        {

        }

        public virtual T SendAsJson(string endpoint, string method = "GET", object body = null!)
        {
            return this.SendAsJson(new WebApiRequest(endpoint, method, body));
        }

        public virtual T SendAsJson(WebApiRequest webApiRequest)
        {
            var record = base.Send(webApiRequest);
            var content = record.HttpResponse.Content.ReadAsStringAsync().Result;
            var response = JsonSerializer.Deserialize<T>(content)!;
            return response;
        }

        /// <summary>
        /// Llamada asincronica que devuelve una respuesta de tipo T deserealizada a partir del json contenido en la respuesta http
        /// </summary>
        /// <param name="webApiRequest"></param>
        /// <param name="cancellation"></param>
        /// <returns></returns>
        public virtual async Task<T> SendAsJsonAsync(
            WebApiRequest webApiRequest,
            CancellationToken cancellation)
        {
            var sendRecord = await this.SendAsync(webApiRequest, cancellation);
            var content = await sendRecord.HttpResponse.Content.ReadAsStringAsync()!;
            var result = JsonSerializer.Deserialize<T>(content)!;
            return result;
        }

        [Obsolete("Nació obsoleto para ser ejemplo de uso de la clase WebApiRequest. No usar porque no permite pasar el cancelationToken")]
        public virtual async Task<T> SendAsJsonAsync(
            string endpoint,
            string method = "GET",
            object body = null!)
        {
            return await this.SendAsJsonAsync(new WebApiRequest(endpoint, method, body), new CancellationToken());
        }



    }
}
