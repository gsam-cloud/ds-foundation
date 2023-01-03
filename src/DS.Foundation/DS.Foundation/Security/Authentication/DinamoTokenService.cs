using DS.Foundation.Extensions;
using DS.Foundation.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DS.Foundation.Security.Authentication
{
    public class DinamoTokenService : IFoundationService
    {
        DinamoCryptographyService cryptographyService;
        public DinamoTokenService(DinamoCryptographyService cryptographyService)
        {
            this.cryptographyService = cryptographyService;
        }

        public DinamoToken Create(string userCode, string userRoleCode)
        {
            var token = new DinamoToken();
            token.UserCode = userCode;
            token.RoleCode = userRoleCode;
            token.Authenticated = true;
            token.VerificationCode = userCode.Length.ToString();
            return token;
        }

        public DinamoToken CreateFromCookie(string cookie)
        {
            var tokenAsJson = this.cryptographyService.Decrypt(cookie);
            var token = JsonSerializer.Deserialize<DinamoToken>(tokenAsJson)!;
            token.Verified = token.UserCode.Length == Convert.ToInt32(token.VerificationCode);
            return token!;
        }

        public string ConvertToCookie(DinamoToken token)
        {
            var tokenAsJson = JsonSerializer.Serialize<DinamoToken>(token);
            var cookie = this.cryptographyService.Encrypt(tokenAsJson);
            return cookie;
        }

    }
}
