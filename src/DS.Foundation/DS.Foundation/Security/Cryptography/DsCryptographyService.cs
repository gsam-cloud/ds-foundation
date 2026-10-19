using System;
using DS.Foundation.Configuration.Options;
using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Options;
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
        /// Uses the <see cref="CryptographyOptions.Key"/> (32 bytes) and <see cref="CryptographyOptions.InitializationVector"/>
        /// (16 bytes), both hexadecimal, loaded by the host application. There are no default values.
        /// </summary>
        /// <param name="options">Cryptography options configured by the host application.</param>
        /// <exception cref="ArgumentNullException"><paramref name="options"/> or its value is null.</exception>
        /// <exception cref="InvalidOperationException">
        /// <c>Key</c> or <c>InitializationVector</c> is missing, blank, not hexadecimal, or has the wrong length.
        /// </exception>
        public DsCryptographyService(IOptions<CryptographyOptions> options)
        {
            if (options?.Value == null) throw new ArgumentNullException(nameof(options));

            _key = ParseHex(options.Value.Key, nameof(CryptographyOptions.Key), KeyLength);
            _initializationVector = ParseHex(options.Value.InitializationVector, nameof(CryptographyOptions.InitializationVector), InitializationVectorLength);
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

        private static byte[] ParseHex(string value, string name, int expectedLength)
        {
            var property = nameof(CryptographyOptions) + "." + name;

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"{property} is not configured. Load {expectedLength} bytes in hexadecimal ({expectedLength * 2} characters) into {nameof(CryptographyOptions)}.");
            }

            byte[] bytes;
            try
            {
                bytes = Bytes.HexToByteArray(value.Trim());
            }
            catch (Exception ex) when (ex is FormatException || ex is OverflowException || ex is ApplicationException || ex is ArgumentException)
            {
                throw new InvalidOperationException($"{property} is not a valid hexadecimal value.", ex);
            }

            if (bytes.Length != expectedLength)
            {
                throw new InvalidOperationException(
                    $"{property} must be {expectedLength} bytes in hexadecimal ({expectedLength * 2} characters), but has {bytes.Length} bytes.");
            }

            return bytes;
        }
    }
}
