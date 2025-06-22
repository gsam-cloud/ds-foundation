using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation
{
    public class Singleton<T> where T : class, new()
    {
        private static T _instancia = null;
        private static readonly object _lock = new object();

        protected Singleton()
        {
        }

        protected Singleton(Singleton<T> obj)
        {
        }


        public static T Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    lock (_lock)
                    {
                        if (_instancia == null)
                        {
                            _instancia = new T();
                        }
                    }
                }
                return _instancia;
            }
        }
    }
}
