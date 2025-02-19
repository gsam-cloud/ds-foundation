using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Collections.Generics
{
    public class SmartQueue<T> : Queue<T>
    {
        public SmartQueue() : base() { }

        public SmartQueue(int capacity) : base(capacity) { }
        public SmartQueue(IEnumerable<T> collection) : base(collection) { }

        public IList<T> Dequeue(int size)
        {
            var result = new List<T>(size);
            for (int i = 0; i < size; i++)
            {
                if (this.Count == 0) break;
                var item = Dequeue();
                result.Add(item);
            }
            return result;
        }

    }
}
