using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing
{
    public class GestorDeLicenciamiento
    {
        public EstadoDelLicenciamiento EstadoDelLicenciamiento { get; private set; }
        public Int32 DiasLicenciados { get; private set; }

        public GestorDeLicenciamiento(string identificador, AplicacionActivable aplicacion, ClaveDeActivacion claveDeActivacion)
        {

            if (claveDeActivacion.Estado == ClaveDeActivacionEstado.Expirada)
            {
                this.EstadoDelLicenciamiento = EstadoDelLicenciamiento.Expirado;
            }
            else if (claveDeActivacion.Estado == ClaveDeActivacionEstado.Invalida)
            {
                this.EstadoDelLicenciamiento = EstadoDelLicenciamiento.ClaveInvalida;
            }
            else if (claveDeActivacion.Estado == ClaveDeActivacionEstado.Valida)
            {
                if (claveDeActivacion.Instalacion != identificador)
                {
                    this.EstadoDelLicenciamiento = EstadoDelLicenciamiento.UnidadInvalida;
                }
                else if (claveDeActivacion.Aplicacion.IdCodificado != aplicacion.IdCodificado)
                {
                    this.EstadoDelLicenciamiento = EstadoDelLicenciamiento.AplicacionInvalida;
                }
                else
                {
                    this.EstadoDelLicenciamiento = EstadoDelLicenciamiento.Activo;
                    var diferencia = claveDeActivacion.ObtenerFechaDeVencimiento().Subtract(DateTime.Now.Date);
                    DiasLicenciados = diferencia.Days;
                }
            }
            else
            {
                throw new ApplicationException("ClaveDeActivacionEstado inesperado.");
            }
        }

    }
}
