using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing.Hardware
{
    internal class CPUEntity
    {
        internal string ID = null;
        internal byte[] GetIdentificationBytes()
        {
            return System.Text.Encoding.Default.GetBytes(this.ID);
        }
    }
}
