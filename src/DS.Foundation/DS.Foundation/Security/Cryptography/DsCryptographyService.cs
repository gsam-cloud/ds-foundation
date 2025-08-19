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

        public DsCryptographyService(IConfiguration configuration)
        {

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
