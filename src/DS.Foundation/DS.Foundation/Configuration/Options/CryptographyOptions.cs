using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options
{
    public class CryptographyOptions
    {
        public const string Cryptography = "System:Cryptography";

        public string? Key { get; set; }

        public string? InitializationVector { get; set; }
    }
}
