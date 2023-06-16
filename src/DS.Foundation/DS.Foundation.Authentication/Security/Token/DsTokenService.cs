using DS.Foundation.Extensions;
using DS.Foundation.Authentication.Security;
using DS.Foundation.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.Security.Token
{
    public class DsTokenService : IFoundationService
    {
        DsCryptographyService cryptographyService;
        public DsTokenService(DsCryptographyService cryptographyService)
        {
            this.cryptographyService = cryptographyService;
        }

        public DsToken Create(string userCode, string userRoleCode)
        {
            var token = new DsToken();
            token.UserCode = userCode;
            token.RoleCode = userRoleCode;
            token.Authenticated = true;
            token.VerificationCode = userCode.Length.ToString();
            return token;
        }

        public DsToken CreateFromCookie(string cookie)
        {
            var tokenAsJson = cryptographyService.Decrypt(cookie);
            var token = JsonSerializer.Deserialize<DsToken>(tokenAsJson)!;
            token.Verified = token.UserCode.Length == Convert.ToInt32(token.VerificationCode);
            return token!;
        }

        public string ConvertToCookie(DsToken token)
        {
            var tokenAsJson = JsonSerializer.Serialize(token);
            var cookie = cryptographyService.Encrypt(tokenAsJson);
            return cookie;
        }

    }
}
