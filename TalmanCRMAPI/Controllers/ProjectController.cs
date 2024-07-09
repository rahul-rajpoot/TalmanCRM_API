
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
        [HttpGet("{PjNo}")]
        public SpProject GetProject(string PjNo)
        {
            return this._btx.GetProjectManager().Get(PjNo);
        }
        [HttpPost]
        [Route("Create/")]
        public SpProject SaveProject([FromBody] SpProject spProject)
        {
            this._btx.GetProjectManager().Create(spProject);
            return spProject;
        }
        [HttpPost]
        [Route("Update/")]
        public SpProject UpdateProject([FromBody] SpProject spProject)
        {
            this._btx.GetProjectManager().Update(spProject);
            return spProject;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
    }
}

