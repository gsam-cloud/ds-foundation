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
                        new Claim(ClaimTypes.NameIdentifier, token.UserCode),
                        new Claim(ClaimTypes.Role, token.RoleCode),
                        new Claim(ClaimTypes.Authentication, token.Authenticated.ToString()),
                        new Claim(ClaimTypes.AuthorizationDecision, token.Verified.ToString()),
                    });


            var jwt = _jsonWebTokenHandler.CreateToken(descriptor);

            return jwt.ToString();
        }

        public DsToken CreateTokenFromCookie(string cookie)
        {
            var token = _jsonWebTokenHandler.ReadJsonWebToken(cookie);
            var dsToken = new DsToken();
            dsToken.UserCode = token.GetClaim(ClaimTypes.NameIdentifier).Value;
            dsToken.RoleCode = token.GetClaim(ClaimTypes.Role).Value;
            dsToken.Authenticated = bool.Parse(token.GetClaim(ClaimTypes.Authentication).Value);
            dsToken.Verified = bool.Parse(token.GetClaim(ClaimTypes.AuthorizationDecision).Value);

            return dsToken;
        }


    }
}
