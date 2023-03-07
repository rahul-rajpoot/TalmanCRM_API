using Business.Facade;
using BusinessTeir.BusinessObjects;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;

public class AuthTokenMiddleware
{
    private readonly RequestDelegate _next;
    private
    const string AUTHTOKEN = "AuthToken";

    private List<string> _guestAccessPaths = new()
        {
            "/Mediflex23/Api/Login",
            "/Mediflex23/Api/ping",
            "/Mediflex23/Api/auth/token",
            "/Mediflex23/Api/auth/refresh",
        };

    public AuthTokenMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!(context.Request != null && context.Request.Path != null && _guestAccessPaths.Any(context.Request.Path.ToString().Contains)))
        {
            if (!context.Request.Method.Equals("OPTIONS"))
            {
                string authToken = context.Request.Query["AuthToken"].ToString();


                if (string.IsNullOrEmpty(authToken) && !context.Request.Headers.TryGetValue(AUTHTOKEN, out var AuthToken))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Api Key was not provided ");
                    return;
                }
                if (!string.IsNullOrEmpty(authToken))
                {
                    authToken = authToken;
                }
                Login login = new AuthManager().GetByAuthToken(authToken);

                if (login == null)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized client");
                    return;
                }

                SignedInUserPrivilege authPrivilages = new SignedInUserPrivilege()
                {
                    recno= login.Recno,
                    loginId = login.Loginid,
                    name = login.Name,
                    authToken = login.AuthToken,
                };

                context.Items.Add("BusinessContext", new BusinessContext(authPrivilages));
            }
        }
        await _next(context);
    }
}