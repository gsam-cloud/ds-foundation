using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Tactica.Entities
{
    public class ArbolCarpetas
    {
        public string RecID { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int Tipo { get; set; }
        public int Orden { get; set; }
        public string IDPadre { get; set; } = "";
        public int Nivel { get; set; }

    }
}
