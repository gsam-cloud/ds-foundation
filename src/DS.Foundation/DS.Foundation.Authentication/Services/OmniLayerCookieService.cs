using DS.Foundation.Services.Extensions;
using Microsoft.AspNetCore.Http;

namespace DS.Foundation.Authentication.Services
{
    public class OmniLayerCookieService : IFoundationService
    {

        public OmniLayerCookieService()
        {
        }

        public string GetCurrentJwt(HttpRequest httpRequest)
        {
            return "";

        }

        public string GetCurrentJwt()
        {
            return "";
        }

    }
}
