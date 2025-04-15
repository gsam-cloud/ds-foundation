using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Reflection
{
    public class VersionProvider
    {
        public int[] GetArray()
        {
            var v = System.Reflection.Assembly.GetEntryAssembly()!.GetName().Version!;
            int i = v.Major;
            int j = v.Minor;
            int k = v.Build;
            var r = Convert.ToInt32(v.Revision);
            int[] arr = new int[] { i, j, k, r };
            return arr;
        }


    }
}
