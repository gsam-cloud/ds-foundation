using DS.Foundation.UserMessage;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.DataIntegration
{
    public class DataLaneContext
    {
        /// <summary>
        /// Diccionario con los parametros de ejecución del DataLane
        /// </summary>
        public Dictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// Contenedor de datos de generados durante la ejecución del DataLane
        /// </summary>
        public Dictionary<string, ICollection> BagContainer { get; set; } = new Dictionary<string, ICollection>();


        /// <summary>
        /// Lista de mensajes para el usuario que inició la ejecución del DataLane
        /// </summary>
        public List<IUserMessage> Messages { get; set; } = new List<IUserMessage>();

        /// <summary>
        /// Indica si el DataLane debe utilizar retención de datos en base de datos existente 
        /// de una ejecución previo y agregando nuevos datos de la ejecución actual.
        /// </summary>
        public bool WithSqlDataRetention { get; set; }

        /// <summary>
        /// Full path del directorio local que puede utilizar el DataLane para almacenar archivos temporales y/o de salida.
        /// </summary>
        public string WorkingDirectory { get; set; } = "";
    }
}
