using System;
using DS.Foundation.Configuration.Options;
using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Configuration;
using DS.Foundation.Security.Cryptography.Effortless;
using DS.Foundation.Security.Cryptography.Effortless.Effortless.Net.Encryption;

namespace DS.Foundation.Security.Cryptography
{

    public class DsCryptographyService : IFoundationService
    {
        private const int KeyLength = 32;
        private const int InitializationVectorLength = 16;

        private readonly byte[] _key;
        private readonly byte[] _initializationVector;

        /// <summary>
        /// Reads <c>Key</c> (32 bytes) and <c>InitializationVector</c> (16 bytes), both hexadecimal, from the
        /// <see cref="CryptographyOptions.SectionName"/> section. There are no default values: the application must configure both.
        /// </summary>
        /// <param name="configuration">Application configuration.</param>
        /// <exception cref="ArgumentNullException"><paramref name="configuration"/> is null.</exception>
        /// <exception cref="InvalidOperationException">
        /// <c>Key</c> or <c>InitializationVector</c> is missing, blank, not hexadecimal, or has the wrong length.
        /// </exception>
        public DsCryptographyService(IConfiguration configuration)
        {
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));

            var section = configuration.GetSection(CryptographyOptions.SectionName);
            _key = ReadHex(section, nameof(CryptographyOptions.Key), KeyLength);
            _initializationVector = ReadHex(section, nameof(CryptographyOptions.InitializationVector), InitializationVectorLength);
        }

        public string CreateHash(string text)
        {
            return Bytes.ByteArrayToHex(Hash.Create(HashType.SHA1, text));
        }

        public string Encrypt(string text)
        {
            return Strings.Encrypt(text, _key, _initializationVector);
        }

        public string Decrypt(string text)
        {
            return Strings.Decrypt(text, _key, _initializationVector);
        }

        private static byte[] ReadHex(IConfigurationSection section, string name, int expectedLength)
        {
            var path = CryptographyOptions.SectionName + ":" + name;
            var value = section[name];

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"'{path}' is not configured. Configure {expectedLength} bytes in hexadecimal ({expectedLength * 2} characters).");
            }

            byte[] bytes;
            try
            {
                bytes = Bytes.HexToByteArray(value.Trim());
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is ApplicationException || ex is ArgumentException)
            {
                throw new InvalidOperationException($"'{path}' is not a valid hexadecimal value.", ex);
            }

            if (bytes.Length != expectedLength)
            {
                throw new InvalidOperationException(
                    $"'{path}' must be {expectedLength} bytes in hexadecimal ({expectedLength * 2} characters), but has {bytes.Length} bytes.");
            }

            return bytes;
        }
    }
}
