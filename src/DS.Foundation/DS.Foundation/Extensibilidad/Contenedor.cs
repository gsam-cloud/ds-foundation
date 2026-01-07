using System;

namespace DS.Foundation.Extensibilidad
{
    public abstract class Contenedor
    {
        public static Contenedor Default { get; set; } = null;

        public Contenedor()
        {

        }

        public virtual void DisplayFormOfType(Type type)
        {

        }
    }
}
