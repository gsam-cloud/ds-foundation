using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;

namespace DS.Foundation.Authentication.ApiKeyAuthentication
{
    public interface IApiKeyValidator
    {
        bool IsValid(string apiKey);
    }

    public class ApiKeyValidator : IApiKeyValidator
    {
        private readonly List<string> _apiKeyList = new List<string>();

        public ApiKeyValidator(IConfiguration configuration)
        {
            var apiKey = configuration["System:ApiKey"];
            if (!string.IsNullOrEmpty(apiKey))
            {
                _apiKeyList.Add(apiKey);
            }
        }

        public bool IsValid(string apiKey)
        {
            return _apiKeyList.Any(x => x == apiKey);
        }
    }
}
