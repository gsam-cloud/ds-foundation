using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DS.Foundation.Data.Tactica.Entities
{
    public class ProductoConPreciosTactica
    {
        public string Codigo { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public decimal Peso { get; set; }
        public int Inhabilitado { get; set; }
        public string CodigoBarras { get; set; } = "";
        public decimal PrecioLista1 { get; set; }
        public decimal PrecioLista2 { get; set; }
        public decimal PrecioLista3 { get; set; }
        public decimal PrecioLista4 { get; set; }
        public decimal PrecioLista5 { get; set; }
        public decimal PrecioLista6 { get; set; }
    }
}
