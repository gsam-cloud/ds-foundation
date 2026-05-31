using DS.Foundation.Authentication.Services;
using Microsoft.AspNetCore.Http;

namespace DS.Foundation.Authentication.Services
{
    public static class OmniLayerCookieServiceAspNetCoreExtensions
    {
        public static string GetCurrentJwt(this OmniLayerCookieService service, HttpRequest httpRequest)
        {
            return service.GetCurrentJwt();
        }
    }
}
