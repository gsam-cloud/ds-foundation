using DS.Foundation.Services.Extensions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Security.Claims;
using System.Text;

namespace DS.Foundation.Authentication.Services
{
    public class JsonWebTokenService : IFoundationService
    {
        private const string _systemCode = "7CBDE";
        private const string _secretKey = "jArxMFEPHYfF9SGx49hAI1l2fWFexVsz";
        private readonly JsonWebTokenHandler _jsonWebTokenHandler = new JsonWebTokenHandler();

        public string CreateJwtFromToken(UserToken token)
        {
            var descriptor = new SecurityTokenDescriptor();
            descriptor.Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, token.UserId.ToString()),
                        new Claim(ClaimTypes.Name, token.Username),
                        new Claim(ClaimTypes.Role, token.GetRolesAsString()),
                        new Claim(ClaimTypes.GroupSid, token.TenantCode),
                    });

            //TODO: get system code from appsettings
            descriptor.Issuer = _systemCode;
            descriptor.IssuedAt = DateTime.UtcNow;
            descriptor.Audience = _systemCode;
            descriptor.Expires = DateTime.UtcNow.AddDays(5);

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            descriptor.SigningCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var jwt = _jsonWebTokenHandler.CreateToken(descriptor);
            return jwt.ToString();
        }

        public UserToken CreateTokenFromJwt(string jwt)
        {
            var token = _jsonWebTokenHandler.ReadJsonWebToken(jwt);

            var userToken = new UserToken();
            userToken.UserId = Convert.ToInt32(token.GetClaim(ClaimTypes.NameIdentifier).Value);
            userToken.UserCode = token.GetClaim(ClaimTypes.NameIdentifier).Value;
            userToken.Username = token.GetClaim(ClaimTypes.Name).Value;
            userToken.TenantCode = token.GetClaim(ClaimTypes.GroupSid).Value;
            userToken.SetRolesAsString(token.GetClaim(ClaimTypes.Role).Value);

            return userToken;
        }
    }
}
