using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica.Entities
{
    public class FacturaPorCliente
    {
        public string IDEmpresa { get; set; } = String.Empty;
        public DateTime FechaEmision { get; set; }
    }
}
