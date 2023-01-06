using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Extensibilidad.Componentes
{
    public abstract class Modulo : Componente
    {
        public List<Submodulo> Items = new List<Submodulo>();

        public Modulo(Contenedor contenedor) : base(contenedor)
        {

        }

        public override IEnumerable<Componente> GetItems()
        {
            return this.Items;
        }

    }
}
