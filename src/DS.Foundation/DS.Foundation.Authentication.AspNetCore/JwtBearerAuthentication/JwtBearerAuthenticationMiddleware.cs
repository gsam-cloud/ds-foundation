using DS.Foundation.Authentication.Services;
using Microsoft.AspNetCore.Http;

namespace DS.Foundation.Authentication.JwtBearerAuthentication
{
    public class JwtBearerAuthenticationMiddleware : IMiddleware
    {
        private readonly JsonWebTokenService _jsonWebTokenService;

        public JwtBearerAuthenticationMiddleware(JsonWebTokenService jsonWebTokenService)
        {
            _jsonWebTokenService = jsonWebTokenService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (context.Request.Headers.ContainsKey("Authorization"))
            {
                var authorizationString = context.Request.Headers["Authorization"].ToString();

                var authorizationArray = authorizationString.Split(' ');
                if (authorizationArray.Length > 0)
                {
                    if (authorizationArray[0].ToUpperInvariant() == "BEARER")
                    {
                        if (authorizationArray.Length > 1)
                        {
                            var jwt = authorizationArray[1];

                            if (!string.IsNullOrEmpty(jwt))
                            {
                                var token = _jsonWebTokenService.CreateTokenFromJwt(jwt);
                                if (token != null)
                                {
                                    context.Items[UserToken.AuthenticationObjectKey] = token;
                                }
                                else
                                {
                                    context.Response.StatusCode = 401;
                                }
                            }
                        }

                    }
                }
            }

            await next(context);
        }
    }
}
