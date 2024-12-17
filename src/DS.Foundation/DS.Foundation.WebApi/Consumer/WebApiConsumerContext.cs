using DS.Foundation.WebApi.Auth;
using DS.Foundation.WebApi.Log;
using DS.Foundation.WebApi.Logging.Loggers;
using DS.Foundation.WebApi.Security;

namespace DS.Foundation.WebApi.Consumer
{
    public class WebApiConsumerContext
    {
        /// <summary>
        /// Sirve para que se loguee cual es la api que se está accediendo
        /// ej: DS.Security, CRM, Sigma, Digip, SAP, Salesforce, etc
        /// </summary>
        public string ApiName { get; set; } = "";

        /// <summary>
        /// Url base del microservicio al que se está accediendo
        /// </summary>
        public string BaseUrl { get; set; } = "";

        /// <summary>
        /// Permite indicar qué métodos HTTP pueden ser ejecutados, y agregar métodos custom si se desea
        /// </summary>
        // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpmethod?view=net-8.0
        // es un hash set para que no haya duplicados, ignore case
        public HashSet<string> SupportedHttpMethods = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            HttpMethod.Get.Method,
            HttpMethod.Post.Method,
            HttpMethod.Put.Method,
            HttpMethod.Delete.Method,
            HttpMethod.Patch.Method,
            HttpMethod.Trace.Method,
            HttpMethod.Head.Method,
            HttpMethod.Connect.Method,
            HttpMethod.Options.Method,
        };
        
        /// <summary>
        /// Url base del microservicio de seguridad
        /// </summary>
        public string SecurityBaseUrl { get; set; } = "";

        /// <summary>
        /// Establece el tiempo de espera antes de abortar la conexión
        /// </summary>
        public long ClientTimeOutInTicks { get; set; } = 30 * 10000000;

        /// <summary>
        /// Especifica el metodo de autenticación contra el microservico
        /// </summary>
        public WebApiAuthentication Authentication { get; set; } = null!;

        /// <summary>
        /// Especifica el metodo de autorización contra el microservicio
        /// </summary>
        public WebApiAuthorization Authorization { get; set; } = null!;

        /// <summary>
        /// WebApiAuthorizer que sabe cómo interpretar los datos de Autenticación para generar los datos de Autorización.
        /// </summary>
        public IWebApiAuthorizer Authorizer { get; set; } = null!;

        /// <summary>
        /// Un logger interno que si existe se puede implementar el envio de información de log a diversos destinos
        /// </summary>
        public IWebApiLogger Logger { get; set; } = new NopWebApiLogger();

        /// <summary>
        /// Especifica el nivel de log a partir del cual loggea información
        /// </summary>
        public int LogLevel { get; set; }

        /// <summary>
        /// Bolsa donde se guardan las respuestas de las llamadas a los endpoints, 
        /// tambien sirve para almacenar información adicional
        /// </summary>
        public Dictionary<string, object> BagContainer { get; set; } = new Dictionary<string, object>();

        /// <summary>
        /// Almacena estadisticas de ejecución de las llamadas a los endpoints.
        /// </summary>
        public List<WebApiStatistic> WebApiStatistics { get; set; } = new List<WebApiStatistic>();

        /// <summary>
        /// Esto contiene información para el usuario.
        /// </summary>
        public List<WebApiMessage> WebApiMessages { get; set; } = new List<WebApiMessage>();

    }
}
