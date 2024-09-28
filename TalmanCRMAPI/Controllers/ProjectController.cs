
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Project/")]
    [ApiController]
    public class ProjectController : RootApiController
    {                
        [HttpGet("list")]
        public ProjectListEnvelope ProjectList([FromQuery] ProjectListHelper listHelper)
        {
            ProjectListEnvelope envelope = this._btx.GetProjectManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{PjRecno}")]
        public SpProject GetProject(int PjRecno)
        {
            return this._btx.GetProjectManager().Get(PjRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public ErrorMessageException SaveProject([FromBody] SpProject PjRecno)
        {
            return this._btx.GetProjectManager().Create(PjRecno);
        }
        [HttpPost]
        [Route("Update/")]
        public SpProject UpdateProject([FromBody] SpProject PjRecno)
        {
            this._btx.GetProjectManager().Update(PjRecno);
            return PjRecno;
        }
        [HttpPost]
        [Route("delete/{PjRecno}")]
        public void delete(int PjRecno)
        {
            this._btx.GetProjectManager().Delete(PjRecno);
        }
        [Route("Inactive/{PjRecno}")]
        public void onInactiveProject(int PjRecno)
        {
            this._btx.GetProjectManager().onInactiveProject(PjRecno);
        }
        [Route("Default/{PjRecno}")]
        public void onDefaultProject(int PjRecno)
        {
            this._btx.GetProjectManager().onDefaultProject(PjRecno);
        }
        [Route("MarkActive/{PjRecno}")]
        public void onActiveProject(int PjRecno)
        {
            this._btx.GetProjectManager().onActiveProject(PjRecno);
        }
        [HttpGet("All/list")]
        public ProjectListEnvelope ReasonList()
        {
            ProjectListEnvelope envelope = this._btx.GetProjectManager().GetDropdownList();
            return envelope;
        }
    }
}

