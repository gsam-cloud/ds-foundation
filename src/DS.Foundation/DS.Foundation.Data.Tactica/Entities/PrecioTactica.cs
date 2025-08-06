using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica.Entities
{
    public class PrecioTactica
    {
        public string RecID { get; set; } = "";
        public string IDProducto { get; set; } = "";
        public string Codigo { get; set; } = "";
        public int NroLista { get; set; }
        public decimal Precio { get; set; }
        public decimal Costo { get; set; }
    }

}
