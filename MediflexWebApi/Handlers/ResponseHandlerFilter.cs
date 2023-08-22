using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json.Linq;

namespace V6.WebApp.Handlers
{
    public class ResponseHandlerFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
             if (context.HttpContext.Response == null)
            {
                throw context.Exception;
            }
            if (context.HttpContext.Response.StatusCode != ((int)HttpStatusCode.Redirect))
            {
                if (context.Result == null || context.Result.ToString() == null || context.Result is EmptyResult)
                {
                    JObject _JObject = new JObject();
                    _JObject.Add("success", true);
                    _JObject.Add("message", "");

                    string json = _JObject.ToString();

                    context.Result = new ContentResult { Content = json, ContentType = "application/json" };
                    base.OnActionExecuted(context);
                }
            }
           //context.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
            //context.HttpContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, DELETE, PUT");
        }
    }

}