using DS.Foundation.Licensing.Hardware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace DS.Foundation.Licensing
{
    public class UnidadAnfitrionaFactory
    {
        //Variable Magica para agregar Aleaoriedad :-)
        public static string M = "s8w87PGjInLd";
        public static UnidadAnfitriona Create()
        {
            var identificador = string.Empty;
            var valido = false;

            try
            {
                var nas = new NAScanner();
                var cpu0 = CPUScanner.CPU0;
                //var hardDriveScanner = new HDScanner();
                //var hd0 = hardDriveScanner.HardDrive;

                if (nas.HasPhysicalAddress && cpu0.ID.IndexOf('0') == -1)
                {

                    var naBytes = nas.PhysicalAddress.GetAddressBytes();
                    var cpuBytes = cpu0.GetIdentificationBytes();
                    var magicBytes = Encoding.UTF8.GetBytes(M);

                    IEnumerable<byte> bytes = naBytes.Concat(cpuBytes).Concat(magicBytes);
                    uint crc = Crc32.Compute(bytes.ToArray());
                    string crcBase36 = Base36.NumberToBase36(crc);

                    identificador = DesplazaResto.Recortar(crcBase36, 7, 4);
                    valido = true;
                }

            }
            catch
            {
                identificador = string.Empty;
                valido = false;
            }

            return new UnidadAnfitriona(identificador, valido);
        }
    }
}
