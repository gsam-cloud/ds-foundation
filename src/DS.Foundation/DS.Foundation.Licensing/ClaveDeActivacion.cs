using DS.Foundation.Licensing.Cryptography;
using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing
{
    public class ClaveDeActivacion : ClaveDeActivacionBase
    {
        private int CodigoDeVencimiento = int.MinValue;

        public override DateTime ObtenerFechaDeVencimiento()
        {
            return CodificadorDeFecha.ConvertirContandoDias(CodigoDeVencimiento);
        }

        /// <summary>
        /// Construye una ClaveDeActivacion del string que lo representa.
        /// </summary>
        /// <param name="claveDeActivacion"></param>
        public ClaveDeActivacion(string claveDeActivacion) : base(claveDeActivacion)
        {
            if (string.IsNullOrEmpty(this.ClavePlana))
            {
                this.Estado = ClaveDeActivacionEstado.Invalida;
            }
            else
            {
                this.Instalacion = this.ClavePlana.Substring(0, 4);
                var vencimientoEnDiasBase36 = this.ClavePlana.Substring(4, 6);
                var aplicacionBase36 = this.ClavePlana.Substring(10, 2);

                this.CodigoDeVencimiento = Convert.ToInt32(Base36.Base36ToNumber(vencimientoEnDiasBase36));

                var app = Convert.ToByte(Base36.Base36ToNumber(aplicacionBase36));
                this.Aplicacion = AplicacionActivable.GetById(app);

                this.Estado = ClaveDeActivacionEstado.Valida;

                var codigoDeVencimientoSiVencieraHoy = CodificadorDeFecha.ConvertirContandoDias(DateTime.Now);
                if (codigoDeVencimientoSiVencieraHoy > this.CodigoDeVencimiento)
                {
                    this.Estado = ClaveDeActivacionEstado.Expirada;
                }
            }

        }


        /// <summary>
        /// Construye una ClaveDeActivacion a partir de los datos de la licencia.
        /// </summary>
        /// <param name="instalacion"></param>
        /// <param name="aplicacion"></param>
        /// <param name="fechaDeVencimiento"></param>
        /// <returns></returns>
        public static ClaveDeActivacion Generar(string instalacion, AplicacionActivable aplicacion, DateTime fechaDeVencimiento)
        {
            var vencimientoEnDias = CodificadorDeFecha.ConvertirContandoDias(fechaDeVencimiento);

            var vencimientoEnDiasBase36 = DesplazaResto.Recortar(
                                            Base36.NumberToBase36(vencimientoEnDias), 6, 6);

            var aplicacionBase36 = DesplazaResto.Recortar(
                                    Base36.NumberToBase36(aplicacion.IdCodificado), 2, 2);

            string clavePlana = instalacion.ToUpper() +
                                vencimientoEnDiasBase36.ToUpper() +
                                aplicacionBase36.ToUpper();

            string claveEncriptada = EncriptadorAlfanumerico.Encriptar(clavePlana);
            string claveEncriptadaYMezclada = EncriptadorAlfanumerico.Mezclar(claveEncriptada);

            string claveDeActivacion = string.Format("{0}-{1}-{2}",
                claveEncriptadaYMezclada.Substring(0, 4),
                claveEncriptadaYMezclada.Substring(4, 4),
                claveEncriptadaYMezclada.Substring(8, 4));

            var clave = new ClaveDeActivacion(claveDeActivacion);

            return clave;
        }
    }
}
