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
    /// Es seguro usarla desde varios hilos productores y consumidores a la vez.
    /// </summary>
    public class BufferProductorConsumidor<T>
    {
        /// <summary>
        /// buffer interno.
        /// </summary>
        private readonly T[] buffer;

        private readonly object sincronizacion = new object();

        /// <summary>
        /// Posicion del proximo elemento a sacar.
        /// </summary>
        private int inicio = 0;

        /// <summary>
        /// Cantidad de elementos guardados.
        /// </summary>
        private int cantidad = 0;

        /// <summary>
        /// constante que indica la cantidad de elementos que se consumen por vez.
        /// </summary>
        private readonly int k = 0;

        /// <summary>
        /// cantidad de elementos del buffer.
        /// </summary>
        private readonly int n = 0;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="n">Cantidad de slots del buffer; guarda como maximo n - 1 elementos.</param>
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
            lock (sincronizacion)
            {
                return SacarSinBloqueo(cantidad);
            }
        }


        /// <summary>
        /// Saca del buffer un lote de k elementos (el valor indicado en el constructor), en el orden en que se pusieron.
        /// </summary>
        /// <returns>Los k elementos, o un arreglo vacío si el buffer tiene menos de k.</returns>
        public T[] Sacar()
        {
            lock (sincronizacion)
            {
                return k > 0 && cantidad >= k ? SacarSinBloqueo(k) : new T[0];
            }
        }


        /// <summary>
        /// Agrega un elemento al buffer. Si el buffer está lleno (n - 1 elementos), lo descarta.
        /// </summary>
        /// <param name="elemento">Elemento a agregar a buffer.</param>
        /// <returns>True si pudo agregar el elemento, o false si fue descartado.</returns>
        public bool Poner(T elemento)
        {
            lock (sincronizacion)
            {
                if (cantidad >= n - 1)
                {
                    return false;
                }

                buffer[(inicio + cantidad) % n] = elemento;
                cantidad++;

                return true;
            }
        }

        /// <summary>
        /// Cantidad de elementos que tiene el buffer.
        /// </summary>
        public int Distancia
        {
            get
            {
                lock (sincronizacion)
                {
                    return cantidad;
                }
            }
        }

        private T[] SacarSinBloqueo(int cuantos)
        {
            var elementos = new T[cuantos];

            for (int i = 0; i < cuantos; i++)
            {
                elementos[i] = buffer[inicio];
                buffer[inicio] = default(T);
                inicio = (inicio + 1) % n;
            }

            cantidad -= cuantos;

            return elementos;
        }
    }
}
