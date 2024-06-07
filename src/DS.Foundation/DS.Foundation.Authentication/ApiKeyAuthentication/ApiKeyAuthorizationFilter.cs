using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Primitives;

namespace DS.Foundation.Authentication.ApiKeyAuthentication
{
    public class ApiKeyAuthorizationFilter : IAuthorizationFilter
    {
        private const string ApiKeyHeaderName = "X-API-Key";

        private readonly IApiKeyValidator _apiKeyValidator;

        public ApiKeyAuthorizationFilter(IApiKeyValidator apiKeyValidator)
        {
            _apiKeyValidator = apiKeyValidator;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var apiKeyValues = context.HttpContext.Response.Headers[ApiKeyHeaderName];
            if (StringValues.IsNullOrEmpty(apiKeyValues))
            {
                context.Result = new UnauthorizedResult();
            }
            else
            {
                var apiKey = apiKeyValues[0];
                if (string.IsNullOrEmpty(apiKey))
                {
                    context.Result = new UnauthorizedResult();
                }
                else
                {
                    if (!_apiKeyValidator.IsValid(apiKey))
                    {
                        context.Result = new UnauthorizedResult();
                    }
                }
            }

        }
    }
}
