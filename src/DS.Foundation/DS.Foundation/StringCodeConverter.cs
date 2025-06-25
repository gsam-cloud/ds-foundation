using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace DS.Foundation
{
    public class StringCodeConverter
    {
        public static string ToBase64(string text)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);
            var base64 = Convert.ToBase64String(bytes);
            return base64;
        }
        public static string FromBase64(string text)
        {
            var bytes = Convert.FromBase64String(text);
            var decodedText = System.Text.Encoding.UTF8.GetString(bytes);
            return decodedText;
        }

        public static string ToHexadecimal(string text)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);
            var hex = HexConverter.ToString(bytes, HexConverter.Casing.Upper);
            return hex;
        }

        public static string FromHexadecimal(string hex)
        {
            var bytes = FromHex(hex);
            var text = System.Text.Encoding.UTF8.GetString(bytes);
            return text;
        }

        public static byte[] FromHex(string hex)
        {
            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return raw;
        }

        public static Guid ToGuid(string text)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(text);
            var hexadecimal = HexConverter.ToString(bytes, HexConverter.Casing.Upper);
            var input = hexadecimal.PadRight(32, '0').Substring(0, 32);
            return Guid.ParseExact(input, "N");
        }
    }
}
