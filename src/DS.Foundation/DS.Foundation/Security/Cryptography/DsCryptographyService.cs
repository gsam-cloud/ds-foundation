using DS.Foundation.Configuration.Options;
using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Configuration;
using DS.Foundation.Security.Cryptography.Effortless;
using DS.Foundation.Security.Cryptography.Effortless.Effortless.Net.Encryption;

namespace DS.Foundation.Security.Cryptography
{

    public class DsCryptographyService : IFoundationService
    {
        private readonly CryptographyOptions _options = new CryptographyOptions();

        /// <summary>
        /// Reads <c>Key</c> and <c>InitializationVector</c> (hexadecimal) from the <see cref="CryptographyOptions.SectionName"/> section.
        /// Each value that is missing or blank falls back to the <see cref="CryptographyOptions"/> default, so data encrypted
        /// before this section was read can still be decrypted.
        /// </summary>
        /// <param name="configuration">Application configuration; may be null to use the defaults.</param>
        public DsCryptographyService(IConfiguration configuration)
        {
            var section = configuration?.GetSection(CryptographyOptions.SectionName);
            var key = section?[nameof(CryptographyOptions.Key)];
            var initializationVector = section?[nameof(CryptographyOptions.InitializationVector)];

            if (!string.IsNullOrWhiteSpace(key))
            {
                _options.Key = key;
            }

            if (!string.IsNullOrWhiteSpace(initializationVector))
            {
                _options.InitializationVector = initializationVector;
            }
        }

        public string CreateHash(string text)
        {
            return Bytes.ByteArrayToHex(Hash.Create(HashType.SHA1, text));
        }

        public string Encrypt(string text)
        {
            return Strings.Encrypt(
                    text,
                    Bytes.HexToByteArray(_options.Key),
                    Bytes.HexToByteArray(_options.InitializationVector));
        }

        public string Decrypt(string text)
        {
            return Strings.Decrypt(
                    text,
                    Bytes.HexToByteArray(_options.Key),
                    Bytes.HexToByteArray(_options.InitializationVector));
        }
    }
}
