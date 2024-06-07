using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Authentication.ApiKeyAuthentication
{
    public interface IApiKeyValidator
    {
        bool IsValid(string apiKey);
    }

    public class ApiKeyValidator : IApiKeyValidator
    {
        private readonly string[] _apiKeyList =
            [
                "TON4latn1X3PYuzFEEtliEtwhx3sdePI",
                "WqTzxE0CasxeWKW6XQDJJ4vUjNfCyD7F",
                "NjhXtKQSkxG67uCjqL2plkIpM3eJvPOE",
                "06mCFNphV5G62EPqa1x0xZifslK8AzvQ",
            ];
        public bool IsValid(string apiKey)
        {
            return _apiKeyList.Any(x => x == apiKey);
        }
    }
}
