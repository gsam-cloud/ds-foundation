using DS.Foundation.WebApi.Surface.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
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

        [Obsolete("Use SendAsJsonAsync. Synchronous SendAsJson blocks the thread and can deadlock when a SynchronizationContext is present.")]
        public virtual T SendAsJson(string endpoint, string method = "GET", object body = null)
        {
            return this.SendAsJson(new WebApiRequest(endpoint, method, body));
        }

        [Obsolete("Use SendAsJsonAsync. Synchronous SendAsJson blocks the thread and can deadlock when a SynchronizationContext is present.")]
        public virtual T SendAsJson(WebApiRequest webApiRequest)
        {
            return SendAsJsonAsync(webApiRequest, CancellationToken.None).GetAwaiter().GetResult();
        }

        public virtual Task<T> SendAsJsonAsync(string endpoint, string method = "GET", object body = null, CancellationToken cancellation = default)
        {
            return SendAsJsonAsync(new WebApiRequest(endpoint, method, body), cancellation);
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
            var httpResponse = await this.SendAsync(webApiRequest, cancellation).ConfigureAwait(false);
            var content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
            var result = JsonSerializer.Deserialize<T>(content);

            if (this.context.KeepDataRecords)
            {
                var id = this.context.GetNextSendId();
                var dataRecord = new DataRecord() { Key = $"DT-{id}" };

                var tt = typeof(T);
                if (tt.IsGenericType)
                {
                    dataRecord.Type = tt.Name.Split('`')[0];
                    dataRecord.GenericType = tt.GenericTypeArguments.Last().Name;
                }
                else
                {
                    dataRecord.Type = tt.Name;
                }
                dataRecord.Value = result;

                lock (this.context.BagContainer)
                {
                    this.context.BagContainer.Add(dataRecord.Key, dataRecord);
                }
            }

            return result;
        }

        public DataRecord GetLastDataRecord()
        {
            var items = this.context.BagContainer.Where(x => x.Key.StartsWith("DT")).ToList();
            if (items.Count == 0)
            {
                return null;
            }
            else
            {
                return (DataRecord)items.Last().Value;
            }
        }
    }
}
