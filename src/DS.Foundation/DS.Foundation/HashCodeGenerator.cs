using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation
{
    public class HashCodeGenerator
    {
        /// <summary>
        /// Generate a hashcode based on hashcode of params objects.
        /// </summary>
        /// <param name="os"></param>
        /// <returns></returns>
        public static int Get(params object[] objects)
        {
            unchecked
            {
                int hash = 1315423911;
                foreach (object o in objects)
                {
                    // string.Empty.GetHashCode() da 5381
                    int oHash = o == null ? 5381 : o.GetHashCode();
                    hash ^= ((hash << 5) + oHash + (hash >> 2));
                }

                return hash;
            }

        }
    }
}
