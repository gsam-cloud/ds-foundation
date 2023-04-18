using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Clients
{
    /// <summary>
    /// Esta clase permite representar a una expresion que va a ser utilizada para filtrar elementos de una respuesta JSON
    /// </summary>
    public class JsonPathExpression
    {
        /// <summary>
        /// Nombre de la propiedad que se va a comparar
        /// </summary>
        public string Property { get; set; }

        /// <summary>
        /// Comparador a ser utilizado por Newtonsoft JsonPath Evaluator
        /// Ej: == <= >= < > !=
        /// </summary>
        public string Comparer { get; set; }

        /// <summary>
        /// Valor que va a ser utilizado en la comparacion
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Indica si el valor de la propiedad Value deberá ser considerado como un string al momento de evaluar la comparacion.
        /// </summary>
        public bool IsValueString { get; set; }
    }
}
