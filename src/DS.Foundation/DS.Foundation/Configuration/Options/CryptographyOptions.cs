namespace DS.Foundation.Configuration.Options
{
    /// <summary>
    /// Key and initialization vector used by <see cref="T:DS.Foundation.Security.Cryptography.DsCryptographyService"/>.
    /// There are no default values: the host application must load both, for example with
    /// <c>services.Configure&lt;CryptographyOptions&gt;(configuration.GetSection(CryptographyOptions.SectionName))</c>.
    /// </summary>
    public class CryptographyOptions
    {
        /// <summary>
        /// Suggested configuration section for binding these options.
        /// </summary>
        public const string SectionName = "System:Cryptography";

        /// <summary>
        /// AES key: 32 bytes in hexadecimal (64 characters). Required.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// AES initialization vector: 16 bytes in hexadecimal (32 characters). Required.
        /// </summary>
        public string InitializationVector { get; set; }
    }
}
