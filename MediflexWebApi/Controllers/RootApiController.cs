
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using EntityModel.Models;
using EntityModel.PartialModel;
using Business.Facade;
using MediflexWebApi.Utils;
using BusinessTeir.Framework.Utils;
using Microsoft.AspNetCore.Mvc.Filters;
using InvoiceService;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/")]
    [ApiController]
    public abstract class RootApiController : Controller
    {
        protected BusinessContext _btx = new BusinessContext(new SignedInUserPrivilege());
        protected CreateInvoiceService createInvoiceService = new CreateInvoiceService();
        public RootApiController()
        {
                                   
        }

        public override void OnActionExecuting(ActionExecutingContext ctx)
        {
            base.OnActionExecuting(ctx);

            if (HttpContext.Items["BusinessContext"] != null)
            {
                this._btx = (BusinessContext)HttpContext.Items["BusinessContext"];
            }
        }

        [HttpPatch]
        protected ApiActionResult SendSuccessResponse()
        {
            ApiActionResult apiActionResult = new ApiActionResult();
            apiActionResult.success = true;
            apiActionResult.message = "";
            return apiActionResult;
        }
    }
}