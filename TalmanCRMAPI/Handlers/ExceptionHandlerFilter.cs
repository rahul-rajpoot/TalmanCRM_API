using System.Net;
using DAOTier.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json.Linq;
using InvalidDataException = DAOTier.Exceptions.InvalidDataException;

namespace V6.WebApp.Handlers
{
    public class ExceptionHandlerFilter : ExceptionFilterAttribute
    {
        /*
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is ValidationErrorException)
            {                
                JObject _JObject = new JObject();                
                _JObject.Add("success", false);
                _JObject.Add("errors", true);
                _JObject.Add("level", 1);

                ValidationErrorException e = (ValidationErrorException)context.Exception;                
                if (e.GetValidationErrors() != null && e.GetValidationErrors().Count > 0)
                {
                    JObject fieldErrors = new JObject();

                    foreach (ValidationError validationError in e.GetValidationErrors())
                    {
                        fieldErrors.Add(validationError.propertyName, validationError.errorMessage);
                    }
                    _JObject.Add("fieldErrors", fieldErrors);                    
                }

                string json = _JObject.ToString();

                var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
                context.Response = resp;
            }
            else if (context.Exception is ErrorMessageException)
            {
                ErrorMessageException e = (ErrorMessageException)context.Exception;

                JObject _JObject = new JObject();
                _JObject.Add("success", e.success);
                _JObject.Add("errors", e.errors);
                _JObject.Add("level", e.level);
                _JObject.Add("errorMsg", e.errorMsg);

                string json = _JObject.ToString();

                var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
                context.Response = resp;
            }
            else if (context.Exception is System.NotImplementedException)
            {
                context.Response = new HttpResponseMessage(HttpStatusCode.NotImplemented);
            }
            else if (context.Exception is InvalidDataException)
            {
                InvalidDataException e = (InvalidDataException)context.Exception;

                JObject _JObject = new JObject();
                _JObject.Add("success", false);
                _JObject.Add("errors", true);
                _JObject.Add("level", 1);
                _JObject.Add("errorMsg", e.message);

                string json = _JObject.ToString();

                var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
                context.Response = resp;
            }
            else if (context.Exception is System.Data.Entity.Validation.DbEntityValidationException)
            {
                System.Data.Entity.Validation.DbEntityValidationException ex = (System.Data.Entity.Validation.DbEntityValidationException)context.Exception;

                string errorMessage = ex.Message;
                if (ex.EntityValidationErrors != null)
                {
                    var validationErrors = ex.EntityValidationErrors.SelectMany(x => x.ValidationErrors).Select(x => x.ErrorMessage);
                    errorMessage = string.Join("\n", validationErrors);
                    errorMessage = string.IsNullOrEmpty(errorMessage) ? ex.Message : errorMessage;
                }

                var exceptionMessage = string.Concat("The validation errors are: \n", errorMessage);

                JObject _JObject = new JObject();
                _JObject.Add("success", false);
                _JObject.Add("errors", true);
                _JObject.Add("level", 1);
                _JObject.Add("errorMsg", exceptionMessage);

                string json = _JObject.ToString();

                var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
                context.Response = resp;
            }
            else if (context.Exception is Exception)
            {
                Exception e = (Exception)context.Exception;

                JObject _JObject = new JObject();
                _JObject.Add("success", false);
                _JObject.Add("errors", true);
                _JObject.Add("level", 1);
                _JObject.Add("errorMsg", e.Message);

                string json = _JObject.ToString();

                var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
                context.Response = resp;
            }
            else
            {
                JObject _JObject = new JObject();
                _JObject.Add("success", false);
                _JObject.Add("errors", true);
                _JObject.Add("level", 1);
                _JObject.Add("errorMsg", "Invalid Request, error raised...");

                string json = _JObject.ToString();

                var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
                context.Response = resp;
            }
            //context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
            //context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, DELETE, PUT");
        }
        */
    }
    
}