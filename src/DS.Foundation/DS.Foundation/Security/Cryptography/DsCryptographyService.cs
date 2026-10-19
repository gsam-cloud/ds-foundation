using System;
using System.Text;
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

        /// <summary>
        /// Encrypts the UTF-16 bytes of <paramref name="text"/> with AES-256 (CBC, ISO10126 padding) and returns Base64.
        /// Not affected by <see cref="Bytes.SetPaddingAndCipherModes"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="text"/> is null or empty.</exception>
        public string Encrypt(string text)
        {
            if (string.IsNullOrEmpty(text)) throw new ArgumentNullException(nameof(text));

            var cipherData = Bytes.Encrypt(Encoding.Unicode.GetBytes(text), _key, _initializationVector,
                Bytes.KeySize.Default, Bytes.DefaultPaddingMode, Bytes.DefaultCipherMode);
            return Convert.ToBase64String(cipherData);
        }

        /// <summary>
        /// Decrypts a value produced by <see cref="Encrypt"/>. Not affected by <see cref="Bytes.SetPaddingAndCipherModes"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="text"/> is null or empty.</exception>
        /// <exception cref="System.Security.Cryptography.CryptographicException">The text was encrypted with another key or IV.</exception>
        public string Decrypt(string text)
        {
            if (string.IsNullOrEmpty(text)) throw new ArgumentNullException(nameof(text));

            var clearData = Bytes.Decrypt(Convert.FromBase64String(text), _key, _initializationVector,
                Bytes.KeySize.Default, Bytes.DefaultPaddingMode, Bytes.DefaultCipherMode);
            return Encoding.Unicode.GetString(clearData);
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
