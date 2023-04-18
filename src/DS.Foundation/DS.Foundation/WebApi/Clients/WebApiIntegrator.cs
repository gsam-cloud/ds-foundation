using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Clients
{
    public abstract class WebApiIntegrator
    {
        /// <summary>
        /// Contiene el segmento final de la url correspondiente al endpoint desde el cual consume datos el WebApiAsRepository.
        /// </summary>
        protected WebApiIntegratorContext integrationContext;

        protected List<string> warnings { get; set; }
        protected List<string> errors { get; set; }

        public WebApiIntegrator(WebApiIntegratorContext integrationContext)
        {
            this.integrationContext = integrationContext;
            this.warnings = new List<string>(0);
            this.errors = new List<string>(0);
        }

        public string[] GetWarnings()
        {
            return warnings.ToArray();
        }

        public string[] GetErrors()
        {
            return errors.ToArray();
        }

        protected void LogInformation(string message, int duration = 0, IRestRequest request = null, IRestResponse response = null, AdditionalLogInfo additionalLogInfo = null)
        {
            if (this.integrationContext.LogLevel > (int)WebApiLogLevelEnum.SinLogging)
            {
                var logMessage = CreateLogEvent(message, duration, request, response, additionalLogInfo);
                this.integrationContext.Logger.Information(logMessage);
            }
        }

        protected void LogError(string message, Exception ex = null, int duration = 0, IRestRequest request = null, IRestResponse response = null, AdditionalLogInfo additionalLogInfo = null)
        {
            if (this.integrationContext.LogLevel > (int)WebApiLogLevelEnum.SinLogging)
            {
                var logExceptionMessage = CreateLogEvent(message, duration, request, response, additionalLogInfo);
                this.integrationContext.Logger.Error(logExceptionMessage, ex);
            }
        }

        protected WebApiLogEvent CreateLogEvent(string message, int duration = 0, IRestRequest request = null, IRestResponse response = null, AdditionalLogInfo additionalLogInfo = null)
        {
            var logEvent = new WebApiLogEvent();

            if (this.integrationContext.LogLevel >= (int)WebApiLogLevelEnum.DatosMinimos)
            {
                logEvent.CurrentLogLevel = this.integrationContext.LogLevel;
                logEvent.Usuario = this.integrationContext.Usuario;
                logEvent.Extremo = (request == null) ? "" : request.Resource;
                logEvent.HttpResponseStatusCode = (response == null) ? 0 : (int)response.StatusCode;
                logEvent.Duration = duration;
                logEvent.Contenido = message;

                if (additionalLogInfo != null)
                {

                }

                if (this.integrationContext.LogLevel >= (int)WebApiLogLevelEnum.DatosExceptoPayload)
                {
                    //agregar datos nivel 2
                    logEvent.Url = this.integrationContext.BaseUrl;

                    if (request != null)
                    {
                        logEvent.HttpRequestMethod = request.Method.ToString();
                        logEvent.HttpRequestHeader = string.Empty;
                    }

                    if (response != null)
                    {
                        logEvent.HttpResponseStatusDescription = response.StatusDescription;

                        var header = response.Headers
                            .Where(p => p.Type == ParameterType.HttpHeader)
                            .Select(p => string.Format("{0}={1}", p.Name, p.Value))
                            .ToArray();

                        logEvent.HttpResponseHeader = string.Join(";", header);
                    }

                    if (this.integrationContext.LogLevel >= (int)WebApiLogLevelEnum.TodosLosDatos)
                    {
                        //agregar datos nivel 3

                        if (request != null)
                        {
                            var body = request.Parameters
                            .Where(p => p.Type == ParameterType.RequestBody)
                            .Select(p => string.Format("{0}={1}", p.Name, p.Value))
                            .ToArray();

                            var requestContent = string.Join(";", body);
                            logEvent.HttpRequestBody = requestContent;

                            logEvent.HttpRequestBodySize = requestContent.Length;
                        }

                        if (response != null)
                        {
                            const int maxLength = 1024;
                            var length = response.Content.Length;

                            logEvent.HttpResponseBody =
                                response.Content.Substring(0, length > maxLength ? maxLength : length);

                            logEvent.HttpResponseBodySize = response.Content.Length;
                        }


                    }
                }

            }

            return logEvent;
        }



        protected void HandleWebApiInformation(IRestClient restClient, IRestRequest request, IRestResponse response, AdditionalLogInfo additionalLogInfo)
        {
            var webApiInfo = WebApiInformationBuilder(restClient, request, response);

            //todo: usar additionalLogInfo
        }


        private WebApiInformation WebApiInformationBuilder(IRestClient restClient, IRestRequest request, IRestResponse response)
        {
            var webApiInfo = new WebApiInformation();
            webApiInfo.Url = restClient.BaseUrl.ToString() + request.Resource;

            var body = request.Parameters
                            .Where(p => p.Type == ParameterType.RequestBody)
                            .Select(p => $"{p.Value}");

            webApiInfo.RequestBody = string.Join(";", body);

            if (response != null)
            {
                webApiInfo.Url = response.ResponseUri.ToString();
                webApiInfo.ResponseStatusCode = $"{(int)response.StatusCode}: {response.StatusCode}";
                webApiInfo.ResponseBody = response.Content;
            }

            return webApiInfo;
        }

    }
}
