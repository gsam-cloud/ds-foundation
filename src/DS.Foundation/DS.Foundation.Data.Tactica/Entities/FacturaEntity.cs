using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Data.Tactica.Entities
{
    public class FacturaEntity
    {
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; } = 0.0m;
        public string IDEmpresa { get; set; } = String.Empty;
    }
}
