using DS.Foundation.Extensions;
using DS.Foundation.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security
{
    public class DsTokenService(DsCryptographyService _dsCryptographyService) : IFoundationService
    {
        public string CreateJwtFromToken(DsToken token)
        {
            var data = JsonSerializer.Serialize(
                token,
                typeof(DsToken),
                DsTokenJsonSerializerContext.Default);

            var jwt = _dsCryptographyService.Encrypt(data);
            return jwt.ToString();
        }

        public DsToken CreateTokenFromJwt(string jwt)
        {
            var data = _dsCryptographyService.Decrypt(jwt);

            var dsToken = JsonSerializer.Deserialize(
                data,
                typeof(DsToken),
                DsTokenJsonSerializerContext.Default);

            return (DsToken)dsToken!;
        }


    }
}
