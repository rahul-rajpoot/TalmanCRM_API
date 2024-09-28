
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Application/")]
    [ApiController]
    public class ApplicationController : RootApiController
    {                
        [HttpGet("list")]
        public ApplicationListEnvelope ApplicationsList([FromQuery] ApplicationListHelper listHelper)
        {
            ApplicationListEnvelope envelope = this._btx.GetApplicationManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{AmRecno}")]
        public SpApplication GetApplication(int AmRecno)
        {
            return this._btx.GetApplicationManager().Get(AmRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public ErrorMessageException SaveApplication([FromBody] SpApplication spApplication)
        {
            return this._btx.GetApplicationManager().Create(spApplication);
        }
        [HttpPost]
        [Route("Update/")]
        public SpApplication UpdateApplication([FromBody] SpApplication spApplication)
        {
            this._btx.GetApplicationManager().Update(spApplication);
            return spApplication;
        }
        [HttpPost]
        [Route("delete/{id}")]
        public void delete(int id)
        {
            this._btx.GetApplicationManager().Delete(id);
        }
        [HttpGet("project/list")]
        public ProjectListEnvelope ProjectNoList()
        {
            ProjectListEnvelope envelope = this._btx.GetProjectManager().GetDropdownList();
            return envelope;
        }
        [HttpGet("All/list")]
        public ApplicationListEnvelope ApplicationList()
        {
            ApplicationListEnvelope envelope = this._btx.GetApplicationManager().GetDropdownAppList();
            return envelope;
        }
        [Route("MarkActive/{AmRecno}")]
        public void onActiveApplication(int AmRecno)
        {
            this._btx.GetApplicationManager().onActiveApplication(AmRecno);
        }
        [Route("Inactive/{AmRecno}")]
        public void onInactiveApplication(int AmRecno)
        {
            this._btx.GetApplicationManager().onInactiveApplication(AmRecno);
        }
    }
}

