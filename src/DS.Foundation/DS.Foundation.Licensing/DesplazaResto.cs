using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing
{
    internal class DesplazaResto
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cadena"></param>
        /// <param name="universo">cantidad de caracteres a los que se expande la cadena medidante un padleft</param>
        /// <param name="agujero">cantidad de caracteres del string resultante</param>
        /// <returns></returns>
        public static string Recortar(string cadena, int universo, int agujero)
        {
            cadena = cadena.PadLeft(universo, '0');

            if (agujero >= universo)
            {
                return cadena;
            }
            else
            {
                var unidad = cadena.Substring(cadena.Length - 1, 1);
                var dividendo = Base36.Base36ToNumber(unidad);
                var resto = Convert.ToInt32(dividendo) % (universo - agujero);
                return cadena.Substring(resto + 1, agujero);
            }
        }

    }
}
