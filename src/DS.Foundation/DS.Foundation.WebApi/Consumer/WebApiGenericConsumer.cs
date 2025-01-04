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

        public virtual T Send(string endpoint, string method = "GET", object body = null!)
        {
            var record = base.Send(new WebApiRequest(endpoint, method, body));
            var content = record.HttpResponse.Content.ReadAsStringAsync().Result;
            var response = JsonSerializer.Deserialize<T>(content)!;
            return response;
        }
    }
}
