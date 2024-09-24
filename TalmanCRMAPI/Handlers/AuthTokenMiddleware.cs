using Business.Facade;
using BusinessTeir.BusinessObjects;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using EntityModel.PartialModel;

public class AuthTokenMiddleware
{
    private readonly RequestDelegate _next;
    private
    const string AUTHTOKEN = "AuthToken";

    private List<string> _guestAccessPaths = new()
        {
            "/TalmanCrm24/Api/Login",
            "/TalmanCrm24/Api/ping",
            "/TalmanCrm24/Api/auth/token",
            "/TalmanCrm24/Api/auth/refresh",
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
                LoginRole loginRole = new AuthManager().GetLoginRole((int)login.RecNo);
                SignedInUserPrivilege authPrivilages = new SignedInUserPrivilege()
                {
                    name = login.Name,
                    loginId = login.LoginId,
                    authToken = login.AuthToken,
                    recno = login.UserType != "C    " ? (int)loginRole.EntityRecNo : (int)login.RecNo,
                    userType = login.UserType,
                    loginRecno = (int)login.RecNo,
                    UserImage=login.UserImage,
                };
                context.Items.Add("BusinessContext", new BusinessContext(authPrivilages));
            }
        }
        await _next(context);
    }
}
