using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Ensambladores
{
    /// <summary>
    /// Define la interface para las clases implementadoras
    /// </summary>
    /// <typeparam name="TContrato"></typeparam>
    /// <typeparam name="TEntidad"></typeparam>
    public interface IImplementadorEnsamblador<TEntidad, TContrato>
        where TEntidad : class
        where TContrato : class
    {
        /// <summary>
        /// Desensambla la entidad sin tener en cuenta las colecciones (las deja vacia). Las referencias a otras entidades solo se ensamblan con el resultado
        /// de DesensamblarSoloId()
        /// </summary>
        /// <param name="entidad"></param>
        /// <returns></returns>
        TContrato Desensamblar(TEntidad entidad);

        TEntidad Ensamblar(TContrato contrato);

        /// <summary>
        /// Desensambla las entidades usando como ejemplo una instancia del contrato. El ensamblador procesara tambien aquellas colecciones que en el contrato
        /// de ejemplo no sean null. Tiene un efecto recursivo por lo tanto tambien se procesaran de esta forma cada intancia de la coleccion usando
        /// como ejemplo la instancia usada como elemento.
        /// </summary>
        /// <param name="entidad"></param>
        /// <param name="ejemplo"></param>
        /// <returns></returns>
        TContrato Desensamblar(TEntidad entidad, TContrato ejemplo);

        /// <summary>
        /// Desensambla solamente el id de la entidad.
        /// </summary>
        /// <param name="entidad"></param>
        /// <returns></returns>
        TContrato DesensamblarSoloId(TEntidad entidad);
    }
}
