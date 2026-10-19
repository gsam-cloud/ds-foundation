using DS.Foundation.Security.Cryptography.Effortless;
using System.Security.Cryptography;
using System.Text;

namespace DS.Foundation.Test.FoundationTests
{
    [CollectionDefinition(Name, DisableParallelization = true)]
    public class CipherModeCollection
    {
        public const string Name = "Effortless cipher modes";
    }

    [Collection(CipherModeCollection.Name)]
    public sealed class EffortlessBytesTests : IDisposable
    {
        private static readonly byte[] ClearData = Encoding.UTF8.GetBytes("Datos de prueba que ocupan más de un bloque AES.");
        private readonly string _directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ds-foundation-tests", Guid.NewGuid().ToString("N"))).FullName;

        public void Dispose()
        {
            Bytes.ResetPaddingAndCipherModes();
            Directory.Delete(_directory, true);
        }

        private string FilePath(string name) => Path.Combine(_directory, name);

        private string WriteClearFile()
        {
            var path = FilePath("clear.bin");
            File.WriteAllBytes(path, ClearData);
            return path;
        }

        [Fact]
        public void EncryptAndDecryptToFile_OverwriteALongerExistingFile()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();
            var clearFile = WriteClearFile();
            var encryptedFile = FilePath("encrypted.bin");
            var decryptedFile = FilePath("decrypted.bin");
            File.WriteAllBytes(encryptedFile, new byte[4096]);
            File.WriteAllBytes(decryptedFile, new byte[4096]);

            Bytes.Encrypt(clearFile, encryptedFile, key, iv);
            Bytes.Decrypt(encryptedFile, decryptedFile, key, iv);

            Assert.Equal(Bytes.Encrypt(ClearData, key, iv).Length, new FileInfo(encryptedFile).Length);
            Assert.Equal(ClearData, Bytes.Decrypt(File.ReadAllBytes(encryptedFile), key, iv));
            Assert.Equal(ClearData, File.ReadAllBytes(decryptedFile));
        }

        [Fact]
        public void DsCryptographyService_IgnoresTheProcessWidePaddingAndCipherMode()
        {
            var options = new DS.Foundation.Configuration.Options.CryptographyOptions
            {
                Key = Bytes.ByteArrayToHex(Bytes.GenerateKey()),
                InitializationVector = Bytes.ByteArrayToHex(Bytes.GenerateIV()),
            };
            var service = new DS.Foundation.Security.Cryptography.DsCryptographyService(Microsoft.Extensions.Options.Options.Create(options));
            var cipherWithDefaults = service.Encrypt("Texto");

            Assert.True(Bytes.SetPaddingAndCipherModes(PaddingMode.PKCS7, CipherMode.ECB));
            var cipherWhileChanged = service.Encrypt("Texto");
            Assert.Equal("Texto", service.Decrypt(cipherWithDefaults));

            Bytes.ResetPaddingAndCipherModes();
            Assert.Equal("Texto", DS.Foundation.Security.Cryptography.Effortless.Effortless.Net.Encryption.Strings.Decrypt(
                cipherWhileChanged, Bytes.HexToByteArray(options.Key), Bytes.HexToByteArray(options.InitializationVector)));
        }

        [Fact]
        public void GenerateKeyAndIV_ReturnSizesForTheKeySize()
        {
            Assert.Equal(32, Bytes.GenerateKey().Length);
            Assert.Equal(16, Bytes.GenerateKey(Bytes.KeySize.Size128).Length);
            Assert.Equal(24, Bytes.GenerateKey(Bytes.KeySize.Size192).Length);
            Assert.Equal(16, Bytes.GenerateIV().Length);
            Assert.Equal(16, Bytes.GenerateIV(Bytes.KeySize.Size128).Length);
            Assert.NotEqual(Bytes.GenerateKey(), Bytes.GenerateKey());
        }

        [Fact]
        public void GenerateKey_FromPassword_IsDeterministic()
        {
            var key = Bytes.GenerateKey("password", "salt-value", Bytes.KeySize.Size256, 1000);

            Assert.Equal(32, key.Length);
            Assert.Equal(key, Bytes.GenerateKey("password", "salt-value", Bytes.KeySize.Size256, 1000));
            Assert.NotEqual(key, Bytes.GenerateKey("other", "salt-value", Bytes.KeySize.Size256, 1000));
        }

        [Fact]
        public void GenerateKey_FromPassword_ValidatesArguments()
        {
            Assert.Throws<ArgumentNullException>(() => Bytes.GenerateKey("", "salt-value", Bytes.KeySize.Default, 1000));
            Assert.Throws<ArgumentNullException>(() => Bytes.GenerateKey("password", null, Bytes.KeySize.Default, 1000));
            Assert.Throws<ArgumentException>(() => Bytes.GenerateKey("password", "abc", Bytes.KeySize.Default, 1000));
        }

        [Theory]
        [InlineData(Bytes.KeySize.Default)]
        [InlineData(Bytes.KeySize.Size128)]
        [InlineData(Bytes.KeySize.Size192)]
        public void EncryptDecrypt_Bytes_RoundTrips(Bytes.KeySize keySize)
        {
            var key = Bytes.GenerateKey(keySize);
            var iv = Bytes.GenerateIV();

            var cipher = Bytes.Encrypt(ClearData, key, iv, keySize);

            Assert.NotEqual(ClearData, cipher);
            Assert.Equal(ClearData, Bytes.Decrypt(cipher, key, iv, keySize));
        }

        [Fact]
        public void EncryptDecrypt_Bytes_DefaultKeySizeOverloadsRoundTrip()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();

            Assert.Equal(ClearData, Bytes.Decrypt(Bytes.Encrypt(ClearData, key, iv), key, iv));
        }

        [Fact]
        public void Decrypt_WithAnotherKey_DoesNotRecoverTheData()
        {
            var iv = Bytes.GenerateIV();
            var cipher = Bytes.Encrypt(ClearData, Bytes.GenerateKey(), iv);

            byte[] decrypted = null;
            try
            {
                decrypted = Bytes.Decrypt(cipher, Bytes.GenerateKey(), iv);
            }
            catch (CryptographicException)
            {
            }

            Assert.NotEqual(ClearData, decrypted);
        }

        [Fact]
        public void EncryptDecrypt_Bytes_ValidateArguments()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();

            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(null, key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(Array.Empty<byte>(), key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(ClearData, Array.Empty<byte>(), iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(ClearData, key, null));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(null, key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(ClearData, null, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(ClearData, key, Array.Empty<byte>()));
            Assert.Throws<ArgumentException>(() => Bytes.Decrypt(Array.Empty<byte>(), key, iv));
        }

        [Fact]
        public void EncryptDecrypt_Files_WithKeyAndIV_RoundTrip()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();
            var encrypted = FilePath("encrypted.bin");
            var decrypted = FilePath("decrypted.bin");

            Bytes.Encrypt(WriteClearFile(), encrypted, key, iv);
            Bytes.Decrypt(encrypted, decrypted, key, iv);

            Assert.Equal(ClearData, File.ReadAllBytes(decrypted));
        }

        [Fact]
        public void EncryptDecrypt_StreamToFile_WithKeyAndIV_RoundTrip()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();
            var encrypted = FilePath("encrypted.bin");
            var decrypted = FilePath("decrypted.bin");

            Bytes.Encrypt(new MemoryStream(ClearData), encrypted, key, iv);
            Bytes.Decrypt(encrypted, decrypted, Convert.ToBase64String(key), Convert.ToBase64String(iv));

            Assert.Equal(ClearData, File.ReadAllBytes(decrypted));
        }

        [Fact]
        public void Encrypt_File_WithGeneratedKey_CanBeDecryptedToAStream()
        {
            var encrypted = FilePath("encrypted.bin");
            Bytes.Encrypt(WriteClearFile(), encrypted, out var key, out var iv);

            using var output = new MemoryStream();
            Bytes.Decrypt(encrypted, output, key, iv);

            Assert.Equal(ClearData, output.ToArray());
        }

        [Fact]
        public void Encrypt_Stream_WithGeneratedKey_CanBeDecryptedToAFile()
        {
            var encrypted = FilePath("encrypted.bin");
            var decrypted = FilePath("decrypted.bin");
            Bytes.Encrypt(new MemoryStream(ClearData), encrypted, out var key, out var iv);

            Bytes.Decrypt(encrypted, decrypted, key, iv);

            Assert.Equal(ClearData, File.ReadAllBytes(decrypted));
        }

        [Fact]
        public void EncryptDecrypt_FilesAndStreams_ValidateArguments()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();
            var stream = new MemoryStream(ClearData);
            var file = FilePath("any.bin");
            var keyText = Convert.ToBase64String(key);
            var ivText = Convert.ToBase64String(iv);

            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt((Stream)null, file, (RijndaelManaged)null));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(stream, "", (RijndaelManaged)null));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(stream, file, (RijndaelManaged)null));

            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt("", file, key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(file, "", key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(file, file, null, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(file, file, key, null));

            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt((Stream)null, file, key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(stream, null, key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(stream, file, Array.Empty<byte>(), iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(stream, file, key, Array.Empty<byte>()));

            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt("", file, out _, out _));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(file, "", out _, out _));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt((Stream)null, file, out _, out _));
            Assert.Throws<ArgumentNullException>(() => Bytes.Encrypt(stream, "", out _, out _));

            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt((Stream)null, stream, null));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(stream, (Stream)null, null));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(stream, stream, null));

            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt("", file, key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, "", key, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, file, (byte[])null, iv));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, file, key, (byte[])null));

            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt("", file, keyText, ivText));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, "", keyText, ivText));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, file, "", ivText));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, file, keyText, ""));

            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt((string)null, stream, keyText, ivText));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, (Stream)null, keyText, ivText));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, stream, "", ivText));
            Assert.Throws<ArgumentNullException>(() => Bytes.Decrypt(file, stream, keyText, null));
        }

        [Theory]
        [InlineData(PaddingMode.PKCS7, CipherMode.OFB)]
        [InlineData(PaddingMode.PKCS7, CipherMode.CTS)]
        [InlineData(PaddingMode.Zeros, CipherMode.CBC)]
        [InlineData(PaddingMode.ANSIX923, CipherMode.OFB)]
        [InlineData(PaddingMode.ANSIX923, CipherMode.CTS)]
        [InlineData(PaddingMode.ISO10126, CipherMode.OFB)]
        [InlineData(PaddingMode.ISO10126, CipherMode.CTS)]
        public void SetPaddingAndCipherModes_RejectsInvalidCombinations(PaddingMode paddingMode, CipherMode cipherMode)
        {
            Assert.False(Bytes.SetPaddingAndCipherModes(paddingMode, cipherMode));
        }

        [Fact]
        public void SetPaddingAndCipherModes_AppliesValidCombinations()
        {
            var key = Bytes.GenerateKey();
            var iv = Bytes.GenerateIV();

            Assert.True(Bytes.SetPaddingAndCipherModes(PaddingMode.PKCS7, CipherMode.CBC));
            var pkcs7Cipher = Bytes.Encrypt(ClearData, key, iv);
            Assert.Equal(pkcs7Cipher, Bytes.Encrypt(ClearData, key, iv));

            Bytes.ResetPaddingAndCipherModes();
            Assert.Equal(ClearData, Bytes.Decrypt(Bytes.Encrypt(ClearData, key, iv), key, iv));
            Assert.NotEqual(Bytes.Encrypt(ClearData, key, iv), Bytes.Encrypt(ClearData, key, iv));
        }

        [Fact]
        public void HexConversion_RoundTrips()
        {
            var bytes = new byte[] { 0x00, 0x0F, 0xAB, 0xFF };

            Assert.Equal("000FABFF", Bytes.ByteArrayToHex(bytes));
            Assert.Equal(bytes, Bytes.HexToByteArray("000FABFF"));
            Assert.Equal(bytes, Bytes.HexToByteArray("000fabff"));
        }

        [Fact]
        public void HexConversion_ValidatesArguments()
        {
            Assert.Throws<ArgumentNullException>(() => Bytes.HexToByteArray(null));
            Assert.Throws<ApplicationException>(() => Bytes.HexToByteArray("ABC"));
            Assert.Throws<ArgumentNullException>(() => Bytes.ByteArrayToHex(null));
        }

        [Fact]
        public void GetRandomBytes_FillsTheBuffer()
        {
            var first = new byte[32];
            var second = new byte[32];

            Bytes.GetRandomBytes(first);
            Bytes.GetRandomBytes(second);

            Assert.NotEqual(first, second);
            Assert.Throws<ArgumentNullException>(() => Bytes.GetRandomBytes(null));
        }
    }
}
