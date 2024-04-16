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
        private const string _secretKey = "jArxMFEPHYfF9SGx49hAI1l2fWFexVsz";

        private readonly JsonWebTokenHandler _jsonWebTokenHandler = new JsonWebTokenHandler();
        public string CreateJwtFromUser(DsToken token)
        {
            var data = JsonSerializer.Serialize(
                token,
                typeof(DsToken),
                DsTokenJsonSerializerContext.Default);

            var descriptor = new SecurityTokenDescriptor();
            descriptor.Subject = new ClaimsIdentity(
                new Claim[] { 
                    new Claim(DsClaimTypes.SystemPayloadData, 
                    _dsCryptographyService.Encrypt(data)) });

            descriptor.Issuer = "system"; //TODO: issuer should be system name or application url
            descriptor.IssuedAt = DateTime.UtcNow;
            descriptor.Audience = "";
            descriptor.Expires = DateTime.UtcNow.AddDays(5);

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            descriptor.SigningCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var jwt = _jsonWebTokenHandler.CreateToken(descriptor);
            return jwt.ToString();
        }

        public DsToken CreateTokenFromCookie(string jwt)
        {
            var token = _jsonWebTokenHandler.ReadJsonWebToken(jwt);
            var encrypted = token.GetClaim(DsClaimTypes.SystemPayloadData).Value;
            var data = _dsCryptographyService.Decrypt(encrypted);

            var dsToken = JsonSerializer.Deserialize(
                data,
                typeof(DsToken),
                DsTokenJsonSerializerContext.Default);

            return (DsToken)dsToken!;
        }


    }
}
