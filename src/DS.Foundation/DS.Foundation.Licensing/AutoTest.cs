using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing
{
    public class AutoTest
    {
        public static bool DesplazaRestoTest()
        {
            var previo = uint.MinValue;
            var actual = uint.MinValue + 1;
            var fibo = uint.MinValue + 1;

            var pass = false;

            try
            {
                do
                {

                    var hexatri = Base36.NumberToBase36(fibo);
                    var id = DesplazaResto.Recortar(hexatri, 7, 4);
                    if (id.Length != 4)
                    {
                        throw new ApplicationException("Longitud de Identificador Invalida");
                    }
                    previo = actual;
                    actual = fibo;
                    fibo = previo + actual;

                }
                while (previo <= actual && actual <= fibo);

                pass = true;

            }
            catch
            {
                pass = false;
            }

            return pass;
        }

        public static bool SecretoNumero36Test()
        {
            var max = Base36.MaxValue;
            var uintmax = Base36.NumberToBase36(uint.MaxValue);
            var intmax = Base36.NumberToBase36(int.MaxValue);
            var bytemax = Base36.NumberToBase36(byte.MaxValue);
            return true;
        }
    }
}
