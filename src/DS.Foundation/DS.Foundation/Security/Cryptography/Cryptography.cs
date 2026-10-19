using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Security.Cryptography
{
    public class Cryptography
    {
        public static string GetMd5Hash(string input)
        {
            var md5Hash = MD5.Create();
            return GetMd5Hash(md5Hash, input);
        }

        public static string GetMd5Hash(MD5 md5Hash, string input)
        {

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }

        public static string InternalHash(string input)
        {

            var md5 = System.Security.Cryptography.MD5.Create();

            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);

            byte[] hash = md5.ComputeHash(inputBytes);

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("X2"));
            }

            return sb.ToString();
        }

        private const string Encrypt256WithoutKeyMessage =
            "This overload has no key and is not supported. Use Encrypt256(string text, byte[] key, byte[] iv) / Decrypt256(string text, byte[] key, byte[] iv).";

        /// <summary>
        /// Not supported: always throws <see cref="NotSupportedException"/>. Use <see cref="Encrypt256(string, byte[], byte[])"/>.
        /// </summary>
        /// <exception cref="NotSupportedException">Always.</exception>
        [Obsolete("Use Encrypt256(string text, byte[] key, byte[] iv) instead. This overload has no key and always throws.")]
        public static string Encrypt256(string text)
        {
            throw new NotSupportedException(Encrypt256WithoutKeyMessage);
        }

        /// <summary>
        /// Not supported: always throws <see cref="NotSupportedException"/>. Use <see cref="Decrypt256(string, byte[], byte[])"/>.
        /// </summary>
        /// <exception cref="NotSupportedException">Always.</exception>
        [Obsolete("Use Decrypt256(string text, byte[] key, byte[] iv) instead. This overload has no key and always throws.")]
        public static string Decrypt256(string text)
        {
            throw new NotSupportedException(Encrypt256WithoutKeyMessage);
        }

        /// <summary>
        /// Encrypts the UTF-16 bytes of <paramref name="text"/> with TripleDES (64-bit blocks, CBC, PKCS7) and returns them as Base64.
        /// The "256" in the name is kept for compatibility; the key is 128 or 192 bits.
        /// </summary>
        /// <param name="text">Text to encrypt.</param>
        /// <param name="key">TripleDES key: 16 or 24 bytes. Get it from configuration or a secret store, never from source code.</param>
        /// <param name="iv">Initialization vector: 8 bytes.</param>
        /// <returns>The encrypted text as Base64.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="text"/>, <paramref name="key"/> or <paramref name="iv"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="key"/> or <paramref name="iv"/> has an invalid length.</exception>
        /// <exception cref="CryptographicException"><paramref name="key"/> is a weak TripleDES key.</exception>
        /// <example>
        /// <code>
        /// string cipher = Cryptography.Encrypt256("texto", key24Bytes, iv8Bytes);
        /// string text = Cryptography.Decrypt256(cipher, key24Bytes, iv8Bytes);
        /// </code>
        /// </example>
        public static string Encrypt256(string text, byte[] key, byte[] iv)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));

            using (var tripleDes = CreateTripleDes(key, iv))
            using (var encryptor = tripleDes.CreateEncryptor())
            {
                byte[] src = Encoding.Unicode.GetBytes(text);
                byte[] dest = encryptor.TransformFinalBlock(src, 0, src.Length);
                return Convert.ToBase64String(dest);
            }
        }

        /// <summary>
        /// Decrypts a Base64 value produced by <see cref="Encrypt256(string, byte[], byte[])"/> with the same key and IV.
        /// </summary>
        /// <param name="text">Encrypted text as Base64.</param>
        /// <param name="key">TripleDES key: 16 or 24 bytes.</param>
        /// <param name="iv">Initialization vector: 8 bytes.</param>
        /// <returns>The decrypted text.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="text"/>, <paramref name="key"/> or <paramref name="iv"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="key"/> or <paramref name="iv"/> has an invalid length.</exception>
        /// <exception cref="FormatException"><paramref name="text"/> is not Base64.</exception>
        /// <exception cref="CryptographicException">The key or IV does not match, or the data is corrupt.</exception>
        public static string Decrypt256(string text, byte[] key, byte[] iv)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));

            using (var tripleDes = CreateTripleDes(key, iv))
            using (var decryptor = tripleDes.CreateDecryptor())
            {
                byte[] src = Convert.FromBase64String(text);
                byte[] dest = decryptor.TransformFinalBlock(src, 0, src.Length);
                return Encoding.Unicode.GetString(dest);
            }
        }

        private static TripleDES CreateTripleDes(byte[] key, byte[] iv)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (key.Length != 16 && key.Length != 24) throw new ArgumentException("The TripleDES key must be 16 or 24 bytes.", nameof(key));
            if (iv == null) throw new ArgumentNullException(nameof(iv));
            if (iv.Length != 8) throw new ArgumentException("The TripleDES initialization vector must be 8 bytes.", nameof(iv));

            var tripleDes = TripleDES.Create();
            try
            {
                tripleDes.Mode = CipherMode.CBC;
                tripleDes.Padding = PaddingMode.PKCS7;
                tripleDes.Key = key;
                tripleDes.IV = iv;
                return tripleDes;
            }
            catch
            {
                tripleDes.Dispose();
                throw;
            }
        }
    }
}
