using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing.Cryptography
{
    internal class EncriptadorAlfanumerico
    {
        private static char[,] codigos = new char[36, 2];

        static EncriptadorAlfanumerico()
        {
            codigos[0, 0] = 'Z'; codigos[0, 1] = '0';
            codigos[1, 0] = '6'; codigos[1, 1] = '1';
            codigos[2, 0] = 'C'; codigos[2, 1] = '2';
            codigos[3, 0] = 'I'; codigos[3, 1] = '3';
            codigos[4, 0] = 'O'; codigos[4, 1] = '4';
            codigos[5, 0] = 'U'; codigos[5, 1] = '5';

            codigos[6, 0] = '1'; codigos[6, 1] = '6';
            codigos[7, 0] = '0'; codigos[7, 1] = '7';
            codigos[8, 0] = 'D'; codigos[8, 1] = '8';
            codigos[9, 0] = 'J'; codigos[9, 1] = '9';
            codigos[10, 0] = 'P'; codigos[10, 1] = 'A';
            codigos[11, 0] = 'V'; codigos[11, 1] = 'B';

            codigos[12, 0] = '2'; codigos[12, 1] = 'C';
            codigos[13, 0] = '8'; codigos[13, 1] = 'D';
            codigos[14, 0] = '7'; codigos[14, 1] = 'E';
            codigos[15, 0] = 'K'; codigos[15, 1] = 'F';
            codigos[16, 0] = 'Q'; codigos[16, 1] = 'G';
            codigos[17, 0] = 'W'; codigos[17, 1] = 'H';

            codigos[18, 0] = '3'; codigos[18, 1] = 'I';
            codigos[19, 0] = '9'; codigos[19, 1] = 'J';
            codigos[20, 0] = 'F'; codigos[20, 1] = 'K';
            codigos[21, 0] = 'E'; codigos[21, 1] = 'L';
            codigos[22, 0] = 'R'; codigos[22, 1] = 'M';
            codigos[23, 0] = 'X'; codigos[23, 1] = 'N';

            codigos[24, 0] = '4'; codigos[24, 1] = 'O';
            codigos[25, 0] = 'A'; codigos[25, 1] = 'P';
            codigos[26, 0] = 'G'; codigos[26, 1] = 'Q';
            codigos[27, 0] = 'M'; codigos[27, 1] = 'R';
            codigos[28, 0] = 'L'; codigos[28, 1] = 'S';
            codigos[29, 0] = 'Y'; codigos[29, 1] = 'T';

            codigos[30, 0] = '5'; codigos[30, 1] = 'U';
            codigos[31, 0] = 'B'; codigos[31, 1] = 'V';
            codigos[32, 0] = 'H'; codigos[32, 1] = 'W';
            codigos[33, 0] = 'N'; codigos[33, 1] = 'X';
            codigos[34, 0] = 'T'; codigos[34, 1] = 'Y';
            codigos[35, 0] = 'S'; codigos[35, 1] = 'Z';

        }

        internal static string Encriptar(string texto)
        {

            StringBuilder sb = new StringBuilder();

            var caracteres = texto.ToCharArray();
            foreach (var c in caracteres)
            {
                byte b = Convert.ToByte(c);
                int indice;

                if (char.IsNumber(c))
                {
                    indice = b - 48;
                }
                else
                {
                    indice = b - 55;
                }


                sb.Append(codigos[indice, 0]);
            }

            return sb.ToString();

        }

        internal static string Desencriptar(string texto)
        {
            StringBuilder sb = new StringBuilder();
            var caracteres = texto.ToCharArray();
            foreach (var c in caracteres)
            {

                for (int i = 0; i <= 36; i++)
                {
                    if (codigos[i, 0] == c)
                    {
                        sb.Append(codigos[i, 1]);
                        break;
                    }
                }
            }

            return sb.ToString();

        }

        /// <summary>
        /// Operacion opuesta a mezclar
        /// </summary>
        /// <param name="texto"></param>
        /// <returns></returns>
        internal static string Ordenar(string texto)
        {
            bool par = (texto.Length % 2) == 0;
            if (!par)
            {
                throw new InvalidOperationException("La cantidad de caracteres debe ser par");
            }

            StringBuilder sb = new StringBuilder();
            int desplazamiento = texto.Length / 2;
            int pasos = desplazamiento;

            for (int i = 0; i < pasos; i++)
            {
                sb.Append(texto[i * 2]);
            }

            for (int i = 0; i < pasos; i++)
            {
                sb.Append(texto[(i * 2) + 1]);
            }

            return sb.ToString();
        }


        /// <summary>
        /// Mezcla los caracteres para marear.
        /// </summary>
        /// <param name="texto"></param>
        /// <returns></returns>
        internal static string Mezclar(string texto)
        {
            bool par = (texto.Length % 2) == 0;
            if (!par)
            {
                throw new InvalidOperationException("La cantidad de caracteres debe ser par");
            }

            StringBuilder sb = new StringBuilder();
            int desplazamiento = texto.Length / 2;
            int pasos = desplazamiento;

            for (int i = 0; i < pasos; i++)
            {
                sb.Append(texto[i]);
                sb.Append(texto[i + desplazamiento]);
            }

            return sb.ToString();
        }

    }
}
