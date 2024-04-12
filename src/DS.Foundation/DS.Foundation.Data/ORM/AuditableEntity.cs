using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.ORM
{
    /// <summary>
    /// Usefull only for a particular auditable method.
    /// 
    /// Cuando se realizan muestas periodicas de un objeto y vamos a ingresar esa informacion en una tabla sin borrar fisicamente el registro anterior.
    /// 
    /// Con solo dos campos: fecha de alta y estado podemos reconstruir la historia del objeto.
    /// 
    /// </summary>
    public abstract class AuditableEntity<T> : AgnosticEntity<T>
    {
        public AuditableEntity()
        {
            this.AudWhen = DateTime.UtcNow.Ticks;
            this.AudWho = "known";
            this.AudWhat = "known";
        }

        public bool Deleted { get; set; }

        public long AudWhen { get; set; }

        public string AudWho { get; set; } = null!;

        public string AudWhat { get; set; } = null!;
    }
}
