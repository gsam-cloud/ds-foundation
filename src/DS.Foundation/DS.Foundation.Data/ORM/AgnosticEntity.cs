using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.ORM
{
    public abstract class AgnosticEntity<T>
    {
        public virtual T Id { get; set; } = default(T);

        public override bool Equals(object obj)
        {
            return EntityEquals(obj);
        }

        public override int GetHashCode()
        {
            return this.Id.GetHashCode();
        }

        protected virtual bool EntityEquals(object other)
        {
            if (other == null || !GetType().IsInstanceOfType(other))
            {
                return false;
            }

            // Compare transient instances.
            return this.Id.Equals(((AgnosticEntity<T>)other).Id);

        }

        // Maintain equality operator semantics for entities.
        public static bool operator ==(AgnosticEntity<T> x, AgnosticEntity<T> y)
        {
            // By default, == and Equals compares references. In order to 
            // maintain these semantics with entities, we need to compare by 
            // identity value. The Equals(x, y) override is used to guard 
            // against null values; it then calls EntityEquals().
            return Object.Equals(x, y);
        }

        // Maintain inequality operator semantics for entities. 
        public static bool operator !=(AgnosticEntity<T> x, AgnosticEntity<T> y)
        {
            return !(x == y);
        }
    }
}
