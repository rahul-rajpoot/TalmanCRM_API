
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/ReleaseSoftware/")]
    [ApiController]
    public class ReleaseSoftwareController : RootApiController
    {                
        [HttpGet("list")]
        public ReleaseSoftwareListEnvelope ReleaseSoftwaresList([FromQuery] ReleaseSoftwareListHelper listHelper)
        {
            ReleaseSoftwareListEnvelope envelope = this._btx.GetReleaseSoftwareManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{RsRecno}")]
        public SpReleaseSoftware GetReleaseSoftware(int RsRecno)
        {
            return this._btx.GetReleaseSoftwareManager().Get(RsRecno);
        }

        [HttpPost]
        [Route("Create/")]
        public SpReleaseSoftware SaveReleaseSoftware([FromBody] SpReleaseSoftware spReleaseSoftware)
        {
            this._btx.GetReleaseSoftwareManager().Create(spReleaseSoftware);
            return spReleaseSoftware;
        }
        [HttpPost]
        [Route("Update/")]
        public SpReleaseSoftware UpdateReleaseSoftware([FromBody] SpReleaseSoftware spReleaseSoftware)
        {
            this._btx.GetReleaseSoftwareManager().Update(spReleaseSoftware);
            return spReleaseSoftware;
        }
       
        [HttpGet("project/list")]
        public ProjectListEnvelope ProjectNoList()
        {
            ProjectListEnvelope envelope = this._btx.GetProjectManager().GetDropdownList();
            return envelope;
        }
    }
}

