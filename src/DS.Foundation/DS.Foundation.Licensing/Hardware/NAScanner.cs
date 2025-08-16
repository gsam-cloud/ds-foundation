using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace DS.Foundation.Licensing.Hardware
{
    internal class NAScanner
    {
        private bool scanned = false;
        private bool hasPhysicalAddress = false;
        private PhysicalAddress physicalAddress = null;

        private void DoScan()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface adapter in nics)
            {
                if (!adapter.IsReceiveOnly)
                {
                    if (adapter.OperationalStatus == OperationalStatus.Up)
                    {
                        physicalAddress = adapter.GetPhysicalAddress();
                        hasPhysicalAddress = true;
                        scanned = true;
                        break;
                    }
                }
            }
        }

        internal bool HasPhysicalAddress
        {
            get
            {
                if (!scanned) DoScan();
                return hasPhysicalAddress;
            }
        }

        internal PhysicalAddress PhysicalAddress
        {
            get
            {
                if (!scanned) DoScan();
                return physicalAddress;
            }
        }
    }
}
