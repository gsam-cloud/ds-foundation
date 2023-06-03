using RestSharp;
using System;
using System.Threading;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.IO;
using DS.Foundation.WebApi.Surface.Contracts;

namespace DS.Foundation.WebApi.Clients
{

    /// <summary>
    /// Esta clase se utilliza para acceder a una webapi de forma genérica.
    /// 
    /// Debido al uso del tipo generérico TData, se ve limitada unicamente a ese tipo (utilizado como DTO)
    /// por tal motivo funciona como un patrón repository.
    /// 
    /// Una posible evolución de esta clase sería SimpleEndpointGroup,
    /// para pasar a llamar WebApiClient a un factory de SimpleEndpointGroups
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class WebApiClient<TData> : WebApiIntegrator<TData>
    {
        public WebApiClient(WebApiIntegratorContext context) : base(context)
        {
        }

        protected override void DoBeforeExecute(IRestRequest req)
        {
            base.DoBeforeExecute(req);

            if (this.context.AuthorizationClient != null)
            {
                this.context.AuthorizationClient.FillRequest(req);
            }
        }

        protected virtual List<TData> CurarDatos(List<TData> data)
        {
            return data;
        }

        protected virtual List<TData> FiltrarDatos(List<TData> data)
        {
            return data;
        }

        public virtual List<TData> Search(string endpoint = "", Method method = Method.GET, object param = null)
        {
            return this.InternalSearch(endpoint, method, param);
        }

        public virtual TData Get(string endpoint = "", Method method = Method.GET, object param = null)
        {
            var contract = InternalExecute(endpoint, method, param);
            var datos = contract.Data;
            var datosFiltrados = FiltrarDatos(datos);
            var datosCurados = CurarDatos(datosFiltrados);
            return datosCurados.FirstOrDefault();
        }

        /// <summary>
        /// Este metodo implementa el consumo NO paginado de los endpoints
        /// </summary>
        /// <param name="method"></param>
        /// <returns></returns>
        protected List<TData> InternalSearch(string endpoint = "", Method method = Method.GET, object param = null)
        {
            var contract = InternalExecute(endpoint, method, param);
            var datos = contract.Data;
            var datosFiltrados = FiltrarDatos(datos);
            var datosCurados = CurarDatos(datosFiltrados);
            return datosCurados;
        }


        /// <summary>
        /// Toma como origen un string al cual considera un JSON bien formado, realiza la deserializacion sobre 
        /// la cual aplica una seleccion de los tokens que cumplan con la condicion de igualdad en la propiedad 
        /// indicada con el valor indicado.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="property"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected string AllowByJsonPathWhen(string content, string property, string value)
        {
            JArray array = Newtonsoft.Json.Linq.JArray.Parse(content);
            var tokens = AllowByJsonPathWhen(array, property, value);
            return ConvertToJSON(tokens);
        }

        protected IEnumerable<JToken> AllowByJsonPathWhen(JArray array, string property, string value)
        {
            IEnumerable<JToken> tokens = new List<JToken>();

            if (array.Count > 0)
            {
                //primero intenta asumiendo que el campo es de tipo string
                tokens = array.SelectTokens("$.[?(@." + property + "=='" + value + "')]");
            }

            //si no se seleccionan tokenks en el primer intento, entonces
            if (array.Count > 0 && tokens != null && !tokens.Any())
            {
                //segundo asumir que el campo es de tipo boolean o nulo
                tokens = array.SelectTokens("$.[?(@." + property + "==" + value + ")]");
            }

            return tokens;
        }


        protected string ConvertToJSON(IEnumerable<JToken> tokens)
        {
            var sb = new StringBuilder();
            using (StringWriter sw = new StringWriter(sb))
            {
                using (JsonWriter writer = new JsonTextWriter(sw))
                {
                    writer.Formatting = Newtonsoft.Json.Formatting.None;
                    writer.WriteStartArray();
                    foreach (var t in tokens)
                    {
                        t.WriteTo(writer);
                    }
                    writer.WriteEndArray();
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Toma como origen un string al cual considera un JSON bien formado, realiza la deserializacion sobre 
        /// la cual aplica varias seleccion de los tokens que cumplan con todas las expresiones indicadas por parametro
        /// </summary>
        /// <param name="content"></param>
        /// <param name="expressions">Lista de JsonPathExpressions</param>
        /// <returns></returns>
        protected string ApplyJsonPathExpressions(string content, IEnumerable<JsonPathExpression> expressions)
        {
            Newtonsoft.Json.Linq.JArray tokens = Newtonsoft.Json.Linq.JArray.Parse(content);
            foreach (var exp in expressions)
            {
                exp.Value = exp.IsValueString ? string.Format("'{0}'", exp.Value) : exp.Value;

                string path = string.Format("$.[?(@.{0}{1}{2})]", exp.Property, exp.Comparer, exp.Value);
                var selectedTokens = tokens.SelectTokens(path);

                tokens.Clear();
                tokens.Add(selectedTokens);
            }

            StringBuilder sb = new StringBuilder();
            using (StringWriter sw = new StringWriter(sb))
            {
                using (JsonWriter writer = new JsonTextWriter(sw))
                {
                    writer.Formatting = Newtonsoft.Json.Formatting.None;
                    writer.WriteStartArray();
                    foreach (var t in tokens)
                    {
                        t.WriteTo(writer);
                    }
                    writer.WriteEndArray();
                }
            }

            return sb.ToString();
        }

    }

}
