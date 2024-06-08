using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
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
        private readonly List<string> _apiKeyList = [];

        public ApiKeyValidator(IConfiguration configuration)
        {
            var apiKey = configuration.GetValue<string>("System:ApiKey");
            if (!string.IsNullOrEmpty(apiKey) )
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
