using DS.Foundation.Security.Cryptography;
using DS.Foundation.Security.Cryptography.Effortless;
using DS.Foundation.Security.Cryptography.Effortless.Effortless.Net.Encryption;
using System.Security.Cryptography;
using System.Text;

namespace DS.Foundation.Test.FoundationTests
{
    [Collection(CipherModeCollection.Name)]
    public class CryptographyTests
    {
        private const string Iv16 = "0123456789abcdef";

        [Fact]
        public void Strings_EncryptDecrypt_WithKeyAndIV_RoundTrips()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();

            var cipher = Strings.Encrypt("Texto secreto ñ", key, iv);

            Assert.NotEqual("Texto secreto ñ", cipher);
            Assert.Equal("Texto secreto ñ", Strings.Decrypt(cipher, key, iv));
        }

        [Fact]
        public void Strings_EncryptDecrypt_WithPassword_RoundTrips()
        {
            var cipher = Strings.Encrypt("Texto secreto", "password", "salt-value", Iv16, Bytes.KeySize.Size256, 1000);

            Assert.Equal("Texto secreto", Strings.Decrypt(cipher, "password", "salt-value", Iv16, Bytes.KeySize.Size256, 1000));
        }

        [Fact]
        public void Strings_EncryptDecrypt_ValidateArguments()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();

            Assert.Throws<ArgumentNullException>(() => Strings.Encrypt("x", null, iv));
            Assert.Throws<ArgumentNullException>(() => Strings.Encrypt("x", key, Array.Empty<byte>()));
            Assert.Throws<ArgumentNullException>(() => Strings.Encrypt("", key, iv));
            Assert.Throws<ArgumentNullException>(() => Strings.Encrypt("", "p", "salt-value", Iv16, Bytes.KeySize.Default, 1));
            Assert.Throws<ArgumentNullException>(() => Strings.Encrypt("x", "", "salt-value", Iv16, Bytes.KeySize.Default, 1));
            Assert.Throws<ArgumentNullException>(() => Strings.Encrypt("x", "p", "", Iv16, Bytes.KeySize.Default, 1));
            Assert.Throws<ArgumentNullException>(() => Strings.Encrypt("x", "p", "salt-value", null, Bytes.KeySize.Default, 1));

            Assert.Throws<ArgumentNullException>(() => Strings.Decrypt("x", Array.Empty<byte>(), iv));
            Assert.Throws<ArgumentNullException>(() => Strings.Decrypt("x", key, null));
            Assert.Throws<ArgumentNullException>(() => Strings.Decrypt(null, key, iv));
            Assert.Throws<ArgumentNullException>(() => Strings.Decrypt("", "p", "salt-value", Iv16, Bytes.KeySize.Default, 1));
            Assert.Throws<ArgumentNullException>(() => Strings.Decrypt("x", null, "salt-value", Iv16, Bytes.KeySize.Default, 1));
            Assert.Throws<ArgumentNullException>(() => Strings.Decrypt("x", "p", null, Iv16, Bytes.KeySize.Default, 1));
            Assert.Throws<ArgumentNullException>(() => Strings.Decrypt("x", "p", "salt-value", "", Bytes.KeySize.Default, 1));
        }

        [Fact]
        public void Strings_CreateSalt_ReturnsTheRequestedLength()
        {
            Assert.Equal(10, Strings.CreateSalt(10).Length);
            Assert.Equal(16, Convert.FromBase64String(Strings.CreateSaltFull(16)).Length);
            Assert.Throws<ArgumentException>(() => Strings.CreateSalt(0));
            Assert.Throws<ArgumentException>(() => Strings.CreateSaltFull(0));
        }

        [Fact]
        public void Strings_CreatePassword_RespectsLengthAndPunctuation()
        {
            var withoutPunctuation = Strings.CreatePassword(150, false);
            var withPunctuation = Strings.CreatePassword(150, true);

            Assert.Equal(150, withoutPunctuation.Length);
            Assert.All(withoutPunctuation, ch => Assert.True(char.IsLetterOrDigit(ch)));
            Assert.Equal(150, withPunctuation.Length);
            Assert.All(withPunctuation, ch => Assert.True(char.IsLetterOrDigit(ch) || char.IsPunctuation(ch)));
            Assert.Throws<ArgumentException>(() => Strings.CreatePassword(0, true));
        }

        public static TheoryData<HashType, HashAlgorithm> HashAlgorithms => new TheoryData<HashType, HashAlgorithm>
        {
            { HashType.MD5, MD5.Create() },
            { HashType.SHA1, SHA1.Create() },
            { HashType.SHA256, SHA256.Create() },
            { HashType.SHA384, SHA384.Create() },
            { HashType.SHA512, SHA512.Create() },
        };

        [Theory]
        [MemberData(nameof(HashAlgorithms))]
        public void Hash_Create_HashesDataPlusSharedKeyAsUnicode(HashType hashType, HashAlgorithm algorithm)
        {
            var expected = algorithm.ComputeHash(Encoding.Unicode.GetBytes("datakey"));

            Assert.Equal(expected, Hash.Create(hashType, "data", "key"));
            Assert.Equal(Convert.ToHexString(expected), Hash.Create(hashType, "data", "key", true));
            Assert.Equal(Convert.ToBase64String(expected), Hash.Create(hashType, "data", "key", false));
            Assert.True(Hash.Verify(hashType, "data", "key", true, Convert.ToHexString(expected)));
            Assert.False(Hash.Verify(hashType, "other", "key", true, Convert.ToHexString(expected)));
        }

        [Fact]
        public void Hash_Create_ValidatesArguments()
        {
            Assert.Equal(Hash.Create(HashType.SHA256, "data"), Hash.Create(HashType.SHA256, "data", ""));
            Assert.Throws<ArgumentOutOfRangeException>(() => Hash.Create((HashType)99, "data"));
            Assert.Throws<ArgumentOutOfRangeException>(() => Hash.Create((HashType)99, "data", "", true));
            Assert.Throws<ArgumentNullException>(() => Hash.Create(HashType.SHA256, null));
            Assert.Throws<ArgumentNullException>(() => Hash.Create(HashType.SHA256, "data", null));
        }

        [Fact]
        public void Cryptography_Md5Hashes_UseHexadecimal()
        {
            Assert.Equal("900150983cd24fb0d6963f7d28e17f72", Cryptography.GetMd5Hash("abc"));
            Assert.Equal("900150983cd24fb0d6963f7d28e17f72", Cryptography.GetMd5Hash(MD5.Create(), "abc"));
            Assert.Equal("900150983CD24FB0D6963F7D28E17F72", Cryptography.InternalHash("abc"));
        }

        [Fact]
        public void Cryptography_Encrypt256AndDecrypt256_AreNotUsableOnThisRuntime()
        {
            // TripleDES only supports 64-bit blocks, so the 128-bit block configuration is rejected.
            Assert.ThrowsAny<CryptographicException>(() => Cryptography.Encrypt256("text"));
            Assert.ThrowsAny<CryptographicException>(() => Cryptography.Decrypt256("dGV4dA=="));
        }

        [Fact]
        public void DsCryptographyService_HashesAndRoundTrips()
        {
            var service = new DsCryptographyService(null);

            Assert.Equal(Convert.ToHexString(SHA1.HashData(Encoding.Unicode.GetBytes("abc"))), service.CreateHash("abc"));
            var cipher = service.Encrypt("Texto");
            Assert.NotEqual("Texto", cipher);
            Assert.Equal("Texto", service.Decrypt(cipher));
        }
    }
}
