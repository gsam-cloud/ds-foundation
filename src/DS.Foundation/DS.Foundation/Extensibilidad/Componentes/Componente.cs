using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Extensibilidad.Componentes
{
    public abstract class Componente
    {
        protected Contenedor contenedor;

        public Guid Id { get; set; }
        public Int32 Code { get; set; }
        public Int32 FunctionCode { get; set; }
        public String Name { get; set; }
        public MemoryStream Image { get; set; }

        public Componente(Contenedor contenedor)
        {
            this.contenedor = contenedor;
        }

        public abstract IEnumerable<Componente> GetItems();

    }
}
