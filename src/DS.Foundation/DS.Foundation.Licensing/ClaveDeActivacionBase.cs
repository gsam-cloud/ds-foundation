using DS.Foundation.Licensing.Cryptography;
using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing
{
    public abstract class ClaveDeActivacionBase
    {
        public ClaveDeActivacionEstado Estado { get; protected set; }
        public AplicacionActivable Aplicacion { get; protected set; }
        public String Instalacion { get; protected set; }

        protected string[] Subclaves = null;
        protected String ClavePlana = string.Empty;

        /// <summary>
        /// Construye una clave de activacion a partir del string que la representa.
        /// </summary>
        /// <param name="claveDeActivacion">El formato correcto de la clave es {AAAA}-{AAAA}, donde A es un caracter alfanumerico. </param>
        public ClaveDeActivacionBase(string claveDeActivacion)
        {
            this.Estado = ClaveDeActivacionEstado.Invalida;

            if (string.IsNullOrEmpty(claveDeActivacion))
            {
                return;
            }

            this.Subclaves = claveDeActivacion.Split('-');
            if (this.Subclaves.Length < 2)
            {
                return;
            }

            if (this.Subclaves.Length > 4)
            {
                return;
            }

            for (int i = 0; i < this.Subclaves.Length; i++)
            {
                if (this.Subclaves[i].Length != 4)
                {
                    return;
                }
            }

            var valor = string.Join(string.Empty, this.Subclaves);
            var claveEncriptada = EncriptadorAlfanumerico.Ordenar(valor);
            this.ClavePlana = EncriptadorAlfanumerico.Desencriptar(claveEncriptada);




        }

        public abstract DateTime ObtenerFechaDeVencimiento();

        public override string ToString()
        {
            return string.Join("-", this.Subclaves);
        }


    }
}
