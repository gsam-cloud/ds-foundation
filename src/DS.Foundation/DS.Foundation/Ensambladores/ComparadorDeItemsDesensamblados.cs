using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Ensambladores
{
    /// <summary>
    /// Implementa un comparador de entidades que se utiliza para verificar si una entidad se encuentra o no en una coleccion.
    /// </summary>
    public class ComparadorDeItemsDesensamblados : IComparer<object>, IEqualityComparer<object>
    {
        private readonly ObjectIDGenerator generadorDeIds = new ObjectIDGenerator();

        #region IComparer<object> Members

        public int Compare(object x, object y)
        {
            bool foo;
            long idx = generadorDeIds.GetId(x, out foo);
            long idy = generadorDeIds.GetId(y, out foo);
            return idx.CompareTo(idy);
        }

        #endregion

        #region IEqualityComparer<object> Members

        bool IEqualityComparer<object>.Equals(object x, object y)
        {
            return ReferenceEquals(x, y);
        }

        int IEqualityComparer<object>.GetHashCode(object obj)
        {
            bool foo;
            return (int)generadorDeIds.GetId(obj, out foo);
        }

        #endregion
    }
}
