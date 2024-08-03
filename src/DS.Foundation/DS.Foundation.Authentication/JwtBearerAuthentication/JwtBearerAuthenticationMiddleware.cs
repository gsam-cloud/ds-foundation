using DS.Foundation.Authentication.Services;
using Microsoft.AspNetCore.Http;

namespace DS.Foundation.Authentication.JwtBearerAuthentication
{
    public class JwtBearerAuthenticationMiddleware(JsonWebTokenService jsonWebTokenService) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            //logger.LogDebug("JwtAuthenticationMiddleware invoked async.");

            if (context.Request.Headers.ContainsKey("Authorization"))
            {
                // Get the token from the Authorization header
                var authorizationString = context.Request.Headers["Authorization"].ToString();

                var authorizationArray = authorizationString.Split(" ");
                if (authorizationArray.Length > 0)
                {
                    if (authorizationArray[0].ToUpperInvariant() == "BEARER")
                    {
                        if (authorizationArray.Length > 1)
                        {
                            var jwt = authorizationArray[1];

                            if (!string.IsNullOrEmpty(jwt))
                            {
                                var token = jsonWebTokenService.CreateTokenFromJwt(jwt);
                                if (token != null)
                                {
                                    context.Items[UserToken.AuthenticationObjectKey] = token;
                                }
                                else
                                {
                                    // If token or userId are invalid, send 401 Unauthorized status
                                    context.Response.StatusCode = 401;
                                }
                            }
                        }

                    }
                }
            }

            // Continue processing the request
            await next(context);

        }
    }
}

