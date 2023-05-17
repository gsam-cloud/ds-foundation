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
    public class WebApiClient<TData> : WebApiIntegrator
    {
        protected const string LAYER = "WebApiClient";
        protected WebApiIntegratorContext context;
        protected string apiName;
        protected string baseUrl;
        protected string autorizationValue;
        protected string autorizationKey = "X-Auth-Token"; //default for sigma
        protected HttpStatusCode statusCodeResponse = HttpStatusCode.InternalServerError;
        protected ResponseStatus ResponseStatus = ResponseStatus.Error;
        protected string ResponseContent { get; private set; } = "";

        public WebApiClient(WebApiIntegratorContext context, string apiName) : base(context)
        {
            this.context = context;
            this.apiName = apiName;
            this.baseUrl = context.BaseUrl;
            this.autorizationValue = context.AuthorizationString;
        }

        protected virtual void DoInitialization()
        {

        }

        protected virtual void DoBeforeExecute(IRestRequest req)
        {

        }

        protected virtual void DoAfterExecute(IRestResponse<ResponseContract<List<TData>>> resp)
        {

        }

        protected virtual void DoBeforeDeserialization(IRestResponse resp)
        {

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

        protected ResponseContract<List<TData>> InternalExecute(string endpoint = "", Method method = Method.GET, object param = null)
        {
            var result = new ResponseContract<List<TData>>();

            try
            {
                var client = new RestClient(this.baseUrl);
                client.Timeout = context.ClientTimeOut * 1000;
                var request = new RestRequest(endpoint, method);
                if (!string.IsNullOrEmpty(this.autorizationKey))
                {
                    request.AddHeader(this.autorizationKey, this.autorizationValue);
                }

                if (param != null) request.AddJsonBody(param);

                DoBeforeExecute(request);

                request.OnBeforeDeserialization =
                    resp =>
                    {
                        this.DoBeforeDeserialization(resp);
                    };

                var timeMeasure = new Stopwatch();
                timeMeasure.Start();

                var requestTask = client.ExecuteAsync<ResponseContract<List<TData>>>(request);
                var responseTask = requestTask.ContinueWith((t) =>
                {
                    var statusCode = t.Result.StatusCode;
                    var responseStatus = t.Result.ResponseStatus;
                    var responseContent = t.Result.Content;
                    timeMeasure.Stop();
                    var duration = Convert.ToInt32(timeMeasure.Elapsed.TotalMilliseconds);
                    context.WebApiStatistics.Add(new WebApiStatistic() { Duration = duration, Endpoint = endpoint });

                    DoAfterExecute(t.Result);

                    try
                    {
                        result = t.Result.Data;
                        if (statusCode == HttpStatusCode.OK)
                        {
                            if (t.Result.ResponseStatus == ResponseStatus.Completed)
                            {


                                this.LogInformation(string.Format("{0}: respuesta recibida", apiName), duration, request, t.Result);
                            }
                            else
                            {
                                var errMsg = string.Format(
                                    "{0}: respuesta recibida,  {1}: {2}", 
                                    apiName, 
                                    t.Result.ResponseStatus.ToString(), t.Result.ErrorMessage);
                                
                                var error = new WebApiErrorMessage(LAYER, null, endpoint);
                                error.Message = string.Format("{0} | StatusCode:{1}", errMsg, (int)statusCode);
                                context.WebApiMessages.Add(error);
                                this.LogError(errMsg, null, duration, request, t.Result);
                            }
                        }
                        else
                        {
                            if ((int)statusCode == 429 && context.HandleTooManyRequests)
                            {
                                //cuando el statucCode es 429 y la integracion maneja la respuesta de sigma
                                //no mostrar error para evita que se llene el log.
                            }
                            else
                            {
                                var errMsg = string.Format(
                                    "{0}: respuesta con error {1} ({2})", 
                                    apiName, 
                                    t.Result.Content,
                                    t.Result.ErrorMessage);

                                var error = new WebApiErrorMessage(LAYER, null, endpoint);
                                error.Message = string.Format("{0} | StatusCode:{1}", errMsg, (int)statusCode);
                                context.WebApiMessages.Add(error);
                                this.LogError(errMsg, null, duration, request, t.Result);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        var msg = string.Format("error procesando respuesta {0}", apiName);
                        var exMsg = string.Format("{0} | {1}", msg, ex.Message);
                        var error = new WebApiErrorMessage(LAYER, ex, endpoint);
                        error.Message = exMsg;
                        context.WebApiMessages.Add(error);
                        this.LogError(msg, ex, duration, request, t.Result);
                    }

                    this.statusCodeResponse = statusCode;
                    this.ResponseStatus = responseStatus;
                    this.ResponseContent = responseContent;

                });

                responseTask.Wait();
            }
            catch (Exception ex)
            {
                var exMsg = string.Format("{0}: request error", apiName);
                var error = new WebApiErrorMessage(LAYER, ex, endpoint);
                error.Message = exMsg;
                context.WebApiMessages.Add(error);
                this.LogError(exMsg, ex);
                throw;
            }

            return result;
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
