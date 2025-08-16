using System;
using System.Collections.Generic;
using System.Text;

namespace DS.Foundation.Licensing.Hardware
{
    internal class HDEntity
    {

        internal string DeviceID = null;
        internal string Model = null;
        internal string InterfaceType = null;
        internal string SerialNumber = null;

        internal byte[] GetIdentificationBytes()
        {
            return System.Text.Encoding.Default.GetBytes(this.SerialNumber);
        }

    }
}
