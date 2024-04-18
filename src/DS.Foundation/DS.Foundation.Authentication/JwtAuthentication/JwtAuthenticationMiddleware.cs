
using DS.Foundation.Authentication.Security;
using Microsoft.AspNetCore.Http;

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
                    context.Items["TenantCode"] = token.User;
                    context.Items["UserCode"] = token.Tenant;
                    context.Items["UserRoles"] = token.Roles.GroupBy(x=>x).Select(x=>x.Key).ToHashSet();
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
