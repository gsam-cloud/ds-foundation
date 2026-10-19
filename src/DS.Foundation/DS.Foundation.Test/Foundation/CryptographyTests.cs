using DS.Foundation.Configuration.Options;
using DS.Foundation.Security.Cryptography;
using DS.Foundation.Security.Cryptography.Effortless;
using DS.Foundation.Security.Cryptography.Effortless.Effortless.Net.Encryption;
using DS.Foundation.Services;
using DS.Foundation.Services.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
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

        [Theory]
        [InlineData(16)]
        [InlineData(24)]
        public void Cryptography_Encrypt256AndDecrypt256_RoundTripWithTripleDes(int keyLength)
        {
            var key = RandomNumberGenerator.GetBytes(keyLength);
            var iv = RandomNumberGenerator.GetBytes(8);

            var cipher = Cryptography.Encrypt256("Texto secreto ñ", key, iv);

            Assert.NotEqual("Texto secreto ñ", cipher);
            Assert.Equal(0, Convert.FromBase64String(cipher).Length % 8);
            Assert.Equal("Texto secreto ñ", Cryptography.Decrypt256(cipher, key, iv));
            Assert.Equal("", Cryptography.Decrypt256(Cryptography.Encrypt256("", key, iv), key, iv));
        }

        [Fact]
        public void Cryptography_Encrypt256_MatchesTripleDesCbcPkcs7()
        {
            var key = RandomNumberGenerator.GetBytes(24);
            var iv = RandomNumberGenerator.GetBytes(8);
            using var tripleDes = TripleDES.Create();
            tripleDes.Key = key;

            var expected = tripleDes.EncryptCbc(Encoding.Unicode.GetBytes("abc"), iv, PaddingMode.PKCS7);

            Assert.Equal(Convert.ToBase64String(expected), Cryptography.Encrypt256("abc", key, iv));
        }

        [Fact]
        public void Cryptography_Encrypt256AndDecrypt256_ValidateArguments()
        {
            var key = RandomNumberGenerator.GetBytes(24);
            var iv = RandomNumberGenerator.GetBytes(8);

            Assert.Throws<ArgumentNullException>(() => Cryptography.Encrypt256(null, key, iv));
            Assert.Throws<ArgumentNullException>(() => Cryptography.Encrypt256("x", null, iv));
            Assert.Throws<ArgumentException>(() => Cryptography.Encrypt256("x", new byte[32], iv));
            Assert.Throws<ArgumentNullException>(() => Cryptography.Encrypt256("x", key, null));
            Assert.Throws<ArgumentException>(() => Cryptography.Encrypt256("x", key, new byte[16]));
            Assert.Throws<ArgumentNullException>(() => Cryptography.Decrypt256(null, key, iv));
            Assert.Throws<ArgumentException>(() => Cryptography.Decrypt256("x", new byte[8], iv));
            Assert.ThrowsAny<CryptographicException>(() => Cryptography.Encrypt256("x", new byte[24], iv));
        }

        [Fact]
        public void Cryptography_Decrypt256_WithAnotherKey_Fails()
        {
            var iv = RandomNumberGenerator.GetBytes(8);
            var cipher = Cryptography.Encrypt256("Texto secreto", RandomNumberGenerator.GetBytes(24), iv);

            string decrypted = null;
            try
            {
                decrypted = Cryptography.Decrypt256(cipher, RandomNumberGenerator.GetBytes(24), iv);
            }
            catch (CryptographicException)
            {
            }

            Assert.NotEqual("Texto secreto", decrypted);
        }

#pragma warning disable CS0618
        [Fact]
        public void Cryptography_Encrypt256AndDecrypt256_WithoutKey_AreNotSupported()
        {
            Assert.Throws<NotSupportedException>(() => Cryptography.Encrypt256("text"));
            Assert.Throws<NotSupportedException>(() => Cryptography.Decrypt256("dGV4dA=="));
        }
#pragma warning restore CS0618

        private static DsCryptographyService CreateService(string key, string iv) =>
            new DsCryptographyService(Options.Create(new CryptographyOptions { Key = key, InitializationVector = iv }));

        [Fact]
        public void DsCryptographyService_HashesAndRoundTrips()
        {
            var service = CreateService(Convert.ToHexString(Bytes.GenerateKey()), Convert.ToHexString(Bytes.GenerateIV()));

            Assert.Equal(Convert.ToHexString(SHA1.HashData(Encoding.Unicode.GetBytes("abc"))), service.CreateHash("abc"));
            var cipher = service.Encrypt("Texto");
            Assert.NotEqual("Texto", cipher);
            Assert.Equal("Texto", service.Decrypt(cipher));
        }

        [Fact]
        public void DsCryptographyService_UsesTheConfiguredKeyAndIV()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();
            var configured = CreateService(Convert.ToHexString(key).ToLowerInvariant(), " " + Convert.ToHexString(iv) + " ");

            var cipher = configured.Encrypt("Texto");

            Assert.Equal("Texto", Strings.Decrypt(cipher, key, iv));
            Assert.Equal("Texto", configured.Decrypt(cipher));
        }

        [Fact]
        public void CryptographyOptions_HasNoDefaultKeyOrIV()
        {
            var options = new CryptographyOptions();

            Assert.Null(options.Key);
            Assert.Null(options.InitializationVector);
            Assert.Equal("System:Cryptography", CryptographyOptions.SectionName);
        }

        [Fact]
        public void DsCryptographyService_RejectsNullOptions()
        {
            Assert.Throws<ArgumentNullException>(() => new DsCryptographyService(null));
            Assert.Throws<ArgumentNullException>(() => new DsCryptographyService(Options.Create<CryptographyOptions>(null)));
        }

        [Fact]
        public void DsCryptographyService_ResolvesFromDependencyInjectionWithBoundOptions()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string>
            {
                [CryptographyOptions.SectionName + ":Key"] = Convert.ToHexString(key),
                [CryptographyOptions.SectionName + ":InitializationVector"] = Convert.ToHexString(iv),
            }).Build();
            var services = new ServiceCollection()
                .AddFoundationServices(new IServiceRepository[] { new DS.Foundation.Services.ServiceRepository() });
            services.Configure<CryptographyOptions>(configuration.GetSection(CryptographyOptions.SectionName));

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<DsCryptographyService>();

            Assert.Equal("Texto", Strings.Decrypt(service.Encrypt("Texto"), key, iv));
        }

        [Fact]
        public void DsCryptographyService_FailsToResolveWhenTheOptionsAreNotLoaded()
        {
            var services = new ServiceCollection()
                .AddFoundationServices(new IServiceRepository[] { new DS.Foundation.Services.ServiceRepository() });

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();

            var exception = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<DsCryptographyService>());
            Assert.Contains("CryptographyOptions.Key", exception.Message);
        }

        public static TheoryData<string, string, string> InvalidCryptographyConfigurations
        {
            get
            {
                var key = new string('a', 64);
                var iv = new string('b', 32);
                return new TheoryData<string, string, string>
                {
                    { null, null, "CryptographyOptions.Key" },
                    { null, iv, "CryptographyOptions.Key" },
                    { " ", iv, "CryptographyOptions.Key" },
                    { key, null, "CryptographyOptions.InitializationVector" },
                    { key, "", "CryptographyOptions.InitializationVector" },
                    { new string('z', 64), iv, "CryptographyOptions.Key" },
                    { "abc", iv, "CryptographyOptions.Key" },
                    { new string('a', 32), iv, "CryptographyOptions.Key" },
                    { key, new string('b', 64), "CryptographyOptions.InitializationVector" },
                };
            }
        }

        [Theory]
        [MemberData(nameof(InvalidCryptographyConfigurations))]
        public void DsCryptographyService_FailsWhenKeyOrIVIsMissingOrInvalid(string key, string iv, string expectedProperty)
        {
            var exception = Assert.Throws<InvalidOperationException>(() => CreateService(key, iv));

            Assert.StartsWith(expectedProperty + " ", exception.Message);
        }
    }
}
