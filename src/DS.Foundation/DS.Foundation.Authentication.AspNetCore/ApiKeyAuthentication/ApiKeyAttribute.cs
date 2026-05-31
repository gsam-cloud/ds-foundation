using Microsoft.AspNetCore.Mvc;

namespace DS.Foundation.Authentication.ApiKeyAuthentication
{
    public class ApiKeyAttribute : ServiceFilterAttribute
    {
        public ApiKeyAttribute() : base(typeof(ApiKeyAuthorizationFilter))
        {
        }
    }
}
