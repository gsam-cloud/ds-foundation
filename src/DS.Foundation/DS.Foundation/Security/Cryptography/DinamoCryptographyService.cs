using DS.Foundation.Configuration.Options;
using DS.Foundation.Extensions;
using Effortless.Net.Encryption;
using Microsoft.Extensions.Configuration;

namespace DS.Foundation.Security.Cryptography
{

    public class DinamoCryptographyService : IFoundationService
    {
        private IConfiguration configuration;
        private CryptographyOptions options;

        public DinamoCryptographyService(IConfiguration configuration)
        {
            this.configuration = configuration;
            this.options = this.configuration
                .GetSection(CryptographyOptions.Cryptography)
                .Get<CryptographyOptions>();

            //usar para generar nueva clave y vector
            //byte[] key = Bytes.GenerateKey();
            //byte[] iv = Bytes.GenerateIV();
        }

        public string CreateHash(string text)
        {
            return Bytes.ByteArrayToHex(Hash.Create(HashType.SHA1, text));
        }

        public string Encrypt(string text)
        {
            return Strings.Encrypt(
                    text,
                    Bytes.HexToByteArray(options.Key),
                    Bytes.HexToByteArray(options.InitializationVector));
        }

        public string Decrypt(string text)
        {
            return Strings.Decrypt(
                    text,
                    Bytes.HexToByteArray(options.Key),
                    Bytes.HexToByteArray(options.InitializationVector));
        }
    }
}
