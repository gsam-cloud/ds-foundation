using DS.Foundation.Extensions;
using Microsoft.IdentityModel.JsonWebTokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security
{
    public class DsTokenService : IFoundationService
    {
        JsonWebTokenHandler _jsonWebTokenHandler;
        public DsTokenService()
        {
            _jsonWebTokenHandler = new JsonWebTokenHandler();
        }
        public string CreateJwtFromUser(DsToken token)
        {
            var descriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor();
            descriptor.Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim(DsClaimTypes.UserCode, token.UserCode),
                        new Claim(DsClaimTypes.TenantCode, token.TenantCode),
                        new Claim(DsClaimTypes.Roles, string.Join("|", token.Roles)),
                        new Claim(DsClaimTypes.TokenVerificationCode, token.TokenVerificationCode.ToString()),
                        new Claim(DsClaimTypes.TenantVerificationCode, token.TenantVerificationCode.ToString()),
                    });

            descriptor.Issuer = "System"; //TODO: issuer should be system name or application url
            descriptor.IssuedAt = DateTime.UtcNow;
            descriptor.Expires = DateTime.UtcNow.AddDays(5);

            var jwt = _jsonWebTokenHandler.CreateToken(descriptor);
            return jwt.ToString();
        }

        public DsToken CreateTokenFromCookie(string jwt)
        {
            var token = _jsonWebTokenHandler.ReadJsonWebToken(jwt);

            var dsToken = new DsToken();
            dsToken.UserCode = token.GetClaim(DsClaimTypes.UserCode).Value;
            dsToken.TenantCode = token.GetClaim(DsClaimTypes.TenantCode).Value;
            dsToken.Roles = token.GetClaim(DsClaimTypes.Roles).Value.Split("|").ToList();
            dsToken.TokenVerificationCode = token.GetClaim(DsClaimTypes.TokenVerificationCode).Value;
            dsToken.TenantVerificationCode = token.GetClaim(DsClaimTypes.TenantVerificationCode).Value;
            
            return dsToken;
        }


    }
}
