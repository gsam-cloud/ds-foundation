using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing.Cryptography
{
    internal class CodificadorDeFecha
    {
        private static DateTime FechaBase = new DateTime(2010, 1, 1);

        internal static int ConvertirContandoDias(DateTime fecha)
        {
            var span = fecha.Subtract(FechaBase);
            return span.Days;
        }

        internal static DateTime ConvertirContandoDias(int codigo)
        {
            DateTime fechaConvertida = FechaBase.AddDays(codigo);
            return fechaConvertida.AddDays(1).AddSeconds(-1);
        }


    }
}
