using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Ensambladores
{
    /// <summary>
    /// Se usa para, momentaneamente, ignorar que una entidad fue desensamblada y asi permitir que se desensamble de nuevo.
    /// </summary>
    public class IgnorarTemporalmenteSiFueDesensamblado : IDisposable
    {
        private readonly object entidad;

        public IgnorarTemporalmenteSiFueDesensamblado(object o)
        {
            entidad = o;
            throw new NotImplementedException();
            //ArbolDeDesensamblado.Instancia.DesmarcarDesensamblado(o);
        }

        #region IDisposable Members

        public void Dispose()
        {
            throw new NotImplementedException();
            //ArbolDeDesensamblado.Instancia.MarcarDesensamblado(entidad);
        }

        #endregion
    }
}
