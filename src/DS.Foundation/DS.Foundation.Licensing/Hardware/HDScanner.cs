using System;
using System.Collections.Generic;
using System.Management;
using System.Text;

namespace DS.Foundation.Licensing.Hardware
{
    internal class HDScanner
    {
        private List<HDEntity> hdCollection = new List<HDEntity>();

        public HDEntity HardDrive
        {
            get
            {
                this.SearchDiskDrives();

                if (hdCollection.Count > 0)
                {
                    return hdCollection[0];
                }
                else
                {
                    return null;
                }
            }
        }

        private void SearchDiskDrives()
        {
            var searcher = new ManagementObjectSearcher("SELECT Model, InterfaceType, DeviceID, SerialNumber FROM Win32_DiskDrive");

            foreach (ManagementObject wmi_HD in searcher.Get())
            {
                HDEntity hd = new HDEntity();

                hd.Model = wmi_HD["Model"].ToString();
                hd.InterfaceType = wmi_HD["InterfaceType"].ToString();
                hd.DeviceID = wmi_HD["DeviceID"].ToString();
                hd.SerialNumber = wmi_HD["SerialNumber"].ToString();

                hdCollection.Add(hd);
            }
        }

    }
}
