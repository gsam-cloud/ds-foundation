using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica.Entities
{
    public class AvanceVentaEntity
    {
        public string IDEmpresa { get; set; } = string.Empty;
        public string IDProducto { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Importe { get; set; }
    }
}
