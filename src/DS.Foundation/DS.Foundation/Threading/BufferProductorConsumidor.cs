using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DS.Foundation.Threading
{
    /// <summary>
    /// Esta clase se utiliza para generar un buffer en memoria de n elementos.
    /// Sirve para transmitir datos entre dos procesos, sin perdidad de informacion con el minimo bloque entre procesos.
    /// </summary>
    public class BufferProductorConsumidor<T>
    {
        /// <summary>
        /// buffer interno.
        /// </summary>
        private T[] buffer;

        /// <summary>
        /// Puntero al slot donde se va a poner el proximo elemento.
        /// </summary>
        private int p = 0;

        /// <summary>
        /// Puntero al slot de donde se va a sacar el proximo elemento.
        /// </summary>
        private int s = 0;

        /// <summary>
        /// constante que indica la cantidad de elementos que se consumen por vez.
        /// </summary>
        private int k = 0;

        /// <summary>
        /// cantidad de elementos del buffer.
        /// </summary>
        private int n = 0;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="n">Cantidad maxima de elementos que puede guardar el buffer</param>
        /// <param name="k">inica la cantidad de elemtos que se consumen por vez, si no existe esa cantidad de elementos se postega hasta que se cumpla la condicion</param>
        public BufferProductorConsumidor(int n, int k)
        {
            this.k = k;
            this.n = n;
            buffer = new T[n];
        }


        /// <summary>
        /// Saca todos los elementos del buffer.
        /// </summary>
        /// <returns></returns>
        public T[] SacarTodos()
        {
            int d = this.Distancia;
            IList<T> elementos = new List<T>();

            for (int i = 0; i < d; i++)
            {
                uint ss = (uint)Interlocked.Increment(ref s);
                elementos.Add(buffer[ss % n]);
            }


            return elementos.ToArray();
        }


        /// <summary>
        /// Saca del buffer un lote de k elementos (el valor indicado en el constructor), en el orden en que se pusieron.
        /// </summary>
        /// <returns>Los k elementos, o un arreglo vacío si el buffer tiene menos de k.</returns>
        public T[] Sacar()
        {
            int d = this.Distancia;
            IList<T> elementos = new List<T>();

            if (d >= k)
            {
                for (int i = 0; i < k; i++)
                {
                    uint ss = (uint)Interlocked.Increment(ref s);
                    elementos.Add(buffer[ss % n]);
                }
            }
            else
            {
                elementos = new T[0];
            }

            return elementos.ToArray();
        }


        /// <summary>
        /// Agrega un elemento al buffer, si el buffer está lleno, lo descarta y loguea en el event viewer
        /// </summary>
        /// <param name="elemento">Elemento a agregar a buffer.</param>
        /// <returns>True si pudo agregar el elemento, o false si fue descartado.</returns>
        public bool Poner(T elemento)
        {
            if (!EstaLleno())
            {
                uint pp = (uint)Interlocked.Increment(ref p);
                buffer[pp % n] = elemento;

                return true;
            }

            return false;
        }

        /// <summary>
        /// Cantidad de elementos que tiene el buffer.
        /// </summary>
        public int Distancia
        {
            get
            {
                int d;

                if (p >= s)
                {
                    d = p - s;
                }
                else
                {
                    d = n - (p - s);
                }

                return d;
            }
        }

        private bool EstaLleno()
        {
            return Distancia == (n - 1);
        }

        private bool EstaVacio()
        {
            return p == s;
        }

    }
}
