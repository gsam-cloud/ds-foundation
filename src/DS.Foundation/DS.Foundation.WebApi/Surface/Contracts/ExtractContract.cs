using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.WebApi.Surface.Contracts
{
    /// <summary>
    /// Este contrato permite especificar los parametros de extraccion de datos
    /// </summary>
    public class ExtractContract
    {
        /// <summary>
        /// Cantidad de elementos en el lote a extraer
        /// </summary>
        public int BatchSize { get; set; }

        /// <summary>
        /// Numero de lote a extraer
        /// </summary>
        public int BatchNumber { get; set; }
    }
}
