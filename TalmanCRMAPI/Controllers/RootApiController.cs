
using Microsoft.AspNetCore.Mvc;
using EntityModel.PartialModel;
using Business.Facade;
using BusinessTeir.Framework.Utils;
using Microsoft.AspNetCore.Mvc.Filters;


namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/")]
    [ApiController]
    public abstract class RootApiController : Controller
    {
        protected BusinessContext _btx = new BusinessContext(new SignedInUserPrivilege());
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