using DS.Foundation.Authentication.Security;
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

namespace DS.Foundation.Authentication.Services
{
    public class DsTokenService : IFoundationService
    {
        private const string _secretKey = "jArxMFEPHYfF9SGx49hAI1l2fWFexVsz";
        private readonly JsonWebTokenHandler _jsonWebTokenHandler = new JsonWebTokenHandler();

        public string CreateJwtFromToken(DsToken token)
        {
            var descriptor = new SecurityTokenDescriptor();
            descriptor.Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.Name, token.Username),
                        new Claim(ClaimTypes.GroupSid, token.TenantCode),
                        new Claim(ClaimTypes.Role, token.GetRolesAsString()),
                    });


            descriptor.Issuer = "system"; //TODO: issuer should be system name or application url
            descriptor.IssuedAt = DateTime.UtcNow;
            descriptor.Audience = "";
            descriptor.Expires = DateTime.UtcNow.AddDays(5);

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            descriptor.SigningCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var jwt = _jsonWebTokenHandler.CreateToken(descriptor);
            return jwt.ToString();
        }

        public DsToken CreateTokenFromJwt(string jwt)
        {
            var token = _jsonWebTokenHandler.ReadJsonWebToken(jwt);

            var dsToken = new DsToken();
            dsToken.Username = token.GetClaim(ClaimTypes.Name).Value;
            dsToken.TenantCode = token.GetClaim(ClaimTypes.GroupSid).Value;
            dsToken.SetRolesAsString(token.GetClaim(ClaimTypes.Role).Value);

            return dsToken;
        }
    }
}
