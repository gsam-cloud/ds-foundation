using DS.Foundation.Authentication.Security;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DS.Foundation.Authentication.JwtAuthentication
{
    public class JwtAuthenticationMiddleware(DsTokenService dsTokenService) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            // Get the token from the Authorization header
            var bearer = context.Request.Headers["Authorization"].ToString();
            var jwt = bearer.Replace("Bearer ", string.Empty);

            if (!string.IsNullOrEmpty(jwt))
            {
                var token = dsTokenService.CreateTokenFromJwt(jwt);
                if (token != null)
                {
                    context.Items[DsToken.JwtAuthenticationMiddlewareObjectKey] 
                        = JsonSerializer.Serialize(token, typeof(DsToken), DsTokenJsonSerializerContext.Default);
                }
                else
                {
                    // If token or userId are invalid, send 401 Unauthorized status
                    context.Response.StatusCode = 401;
                }
            }

            // Continue processing the request
            await next(context);
        }
    }
}
