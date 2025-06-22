using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DS.Foundation.Security.Cryptography
{
    public class AlgorithmPassthrough
    {
        internal int[] ints = new int[] { 1, 2, 3, 4 };
        internal bool Check(string text)
        {
            var idx = GetIdx(text);
            var now = DateTime.Now;
            var week = now.DayOfYear / 7;
            if (week < idx)
            {
                return true;
            }
            var ha = Cryptography.InternalHash(text);
            var nf = GetText(idx);
            if (File.Exists(nf))
            {
                var content = new StreamReader(nf).ReadToEnd();
                if (content.Contains(ha))
                {
                    return true;
                }
            }
            return false;
        }

        internal long GetIdx(string text)
        {
            var v = System.Reflection.Assembly.GetEntryAssembly().GetName().Version;
            int i = v.Major + ints[0];
            int j = v.Minor + ints[1];
            int k = v.Build + ints[2];
            int r = v.Revision + ints[3];
            int q = 2;
            return r - (ints[q] * q);
        }

        internal string GetText(long idx)
        {
            var arr = new int[] { 98, 114, 105, 100, 103, 101, 46, 108, 105, 99 };
            var sb = new StringBuilder();
            foreach (var a in arr)
            {
                if (arr.Length > idx)
                {
                    var k = arr[idx];
                }
                sb.Append(Convert.ToChar(a));
            }
            return sb.ToString();
        }

        internal string ConvertToString(int[] arr)
        {
            var a = 0;
            var i = arr[0] + ints[a];
            var j = arr[1] + ints[a + 1];
            var k = arr[2] + ints[a + 2];
            var l = arr[3] + ints[a + 3];
            var n = i * j * k * l;
            var st = Cryptography.InternalHash(n.ToString());
            return st;
        }
    }
}
