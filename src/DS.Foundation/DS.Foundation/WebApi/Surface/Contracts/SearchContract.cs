using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{

    /// <summary>
    /// Este contrato permite especificar los parametros de búsqueda
    /// </summary>
    public class SearchContract
    {
        public List<ParamContract> Parameters { get; set; } = new List<ParamContract>();
    }

    public class ParamContract
    {
        public string Field { get; set; }

        /// <summary>
        /// =,<,>
        /// </summary>
        public string Operator { get; set; }

        public string Value { get; set; }

        /// <summary>
        /// Distinguir minusculas y mayusculas, por defecto no.
        /// </summary>
        public bool CaseSensitive { get; set; }
    }
}
