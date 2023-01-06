using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Ensambladores
{
    /// <summary>
    /// Persiste en una sesion de desensamblado (que coincide con un request) que entidades fueron desensambladas
    /// </summary>
    public class ArbolDeDesensamblado
    {
        private readonly HashSet<object> desensamblados = new HashSet<object>(new ComparadorDeItemsDesensamblados());

        /// <summary>
        /// Marca a la entidad como desensamblada. Futuras llamadas a FueDesensamblado(o) devolveran true.
        /// </summary>
        /// <param name="o"></param>
        public void MarcarDesensamblado(object o)
        {
            desensamblados.Add(o);
        }

        /// <summary>
        /// Dice si o ya fue desensamblado
        /// </summary>
        /// <param name="o"></param>
        /// <returns>true si ya se ha llamado a MarcarDesensamblado(o) en este request</returns>
        public bool FueDesensamblado(object o)
        {
            return !desensamblados.Add(o);
        }

        /// <summary>
        /// Hace que proximas llamadas a FueDesensamblado(o) devuelvan false.
        /// Es dudosa la utilidad de este metodo, se implementa porque es trivial hacerlo y puede ser conveniente en algun momento
        /// </summary>
        /// <param name="o"></param>
        public void DesmarcarDesensamblado(object o)
        {
            desensamblados.Remove(o);
        }
    }
}
