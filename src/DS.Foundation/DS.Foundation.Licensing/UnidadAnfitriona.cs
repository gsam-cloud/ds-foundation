using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing
{
    public class UnidadAnfitriona
    {
        public bool Valido { get; private set; }
        public string Identificador { get; private set; }
        public UnidadAnfitriona(string identificador, bool valido)
        {
            this.Identificador = identificador;
            this.Valido = valido;
        }
    }
}
