using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.ORM
{
    public abstract class DapperGuidEntity : AgnosticEntity<Guid>
    {
        public DapperGuidEntity()
        {
            this.Id = Guid.NewGuid();
        }
    }
}
