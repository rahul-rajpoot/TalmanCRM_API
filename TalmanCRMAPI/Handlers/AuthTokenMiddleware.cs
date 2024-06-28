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
            "/V22/Api/Login",
            "/V22/Api/ping",
            "/V22/Api/auth/token",
            "/V22/Api/auth/refresh",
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
                //Igxxusere igxxusere = new AuthManager().GetByAuthToken(authToken);
                
                //if (igxxusere == null)
                //{
                //    context.Response.StatusCode = 401;
                //    await context.Response.WriteAsync("Unauthorized client");
                //    return;
                //}

                //List<Igxxurole> roles = new AuthManager().GetRoles(igxxusere.UserId);
                //if (roles != null)
                //{
                //    Igxxurole? customerRole = roles.FirstOrDefault(x => x.RoleName.Equals( Role.Customer ));
                    
                //    if (customerRole != null)
                //    {
                //        igxxusere.isCustomer = true;
                //    }
                //}

                //List<Igxxgrope> groups = new AuthManager().GetGroups(igxxusere.UserId);
                //List<Igxxacce> accessPermissions = new AuthManager().GetAccessPermissions(igxxusere.UserId, roles, groups);


                SignedInUserPrivilege authPrivilages = new SignedInUserPrivilege()
                {
                //    userId = igxxusere.UserId,
                //    username = igxxusere.UserName,
                //    email = igxxusere.EmailAddress,
                //    depotCode = igxxusere.DepotCode,
                //    isAccountManager = igxxusere.IsAccountManager ?? false,
                //    isVerticalManager = igxxusere.IsVerticalManager ?? false,
                //    isNationalManager = igxxusere.IsNationalManager,
                //    isCustomer = igxxusere.isCustomer ?? false,
                //    isDepotUser = igxxusere.IsDepotUser == null || igxxusere.IsDepotUser == 0 ? false : true,
                //    roles = roles,
                //    groups = groups,
                //    accessPermissions = accessPermissions
                };


                
                context.Items.Add("BusinessContext", new BusinessContext(authPrivilages));
            }
        }
        await _next(context);
    }
}