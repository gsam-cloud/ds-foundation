using DS.Foundation.Identifiers;
using System;

namespace DS.Foundation.Data.ORM
{
    public abstract class DapperGuidEntity : AgnosticEntity<Guid>
    {
        public DapperGuidEntity()
        {
            this.Id = UuidV7.Create();
        }
    }
}
