using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Configuration.Options
{
    public class CryptographyOptions
    {
        /// <summary>
        /// Configuration section read by <see cref="T:DS.Foundation.Security.Cryptography.DsCryptographyService"/>.
        /// </summary>
        public const string SectionName = "System:Cryptography";

        public string Key { get; set; } = "BB4936C2EBC62B9BCE3CF7B81572C3EBADAA638FDE9FEBCA57886A4961D8A439";

        public string InitializationVector { get; set; } = "B71C967D5EA2F69EE97FC54D63B29435";
    }
}
