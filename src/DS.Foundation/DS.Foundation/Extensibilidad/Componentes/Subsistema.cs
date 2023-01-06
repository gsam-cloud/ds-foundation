using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Extensibilidad.Componentes
{
    public abstract class Subsistema : Componente
    {
        public List<Modulo> Items = new List<Modulo>();

        public Subsistema(Contenedor contenedor) : base(contenedor)
        {
        }

        public override IEnumerable<Componente> GetItems()
        {
            return this.Items;
        }
    }
}
