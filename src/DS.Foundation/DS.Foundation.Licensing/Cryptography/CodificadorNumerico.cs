using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing.Cryptography
{
    internal class CodificadorNumerico
    {
        internal static byte Codificar(byte valor)
        {
            byte nibble1 = (byte)(valor & 0x0F);
            byte nibble2 = (byte)(valor & 0xF0);

            byte newnibble1 = (byte)(nibble2 >> 4);
            byte newnibble2 = (byte)(nibble1 << 4);

            byte codificado = (byte)(newnibble1 | newnibble2);

            return codificado;
        }
    }
}
