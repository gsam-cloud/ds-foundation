using System;
using System.Collections.Generic;
using System.IO;

namespace DS.Foundation.Extensibilidad.Componentes
{
    public abstract class Componente
    {
        protected Contenedor contenedor;

        public Guid Id { get; set; }
        public Int32 Code { get; set; }
        public Int32 FunctionCode { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }
        public String Icon { get; set; }
        public MemoryStream Image { get; set; }
        public String EntryUrl { get; set; }

        public Componente()
        {
            this.contenedor = Contenedor.Default;
        }

        public Componente(Contenedor contenedor)
        {
            this.contenedor = contenedor;
        }

        public abstract IEnumerable<Componente> GetItems();

    }
}
