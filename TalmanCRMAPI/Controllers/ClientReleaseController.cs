
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/ClientRelease/")]
    [ApiController]
    public class ClientReleaseController : RootApiController
    {                
        [HttpGet("list")]
        public ClientReleaseListEnvelope LocationsList([FromQuery] ClientReleaseListHelper listHelper)
        {
            ClientReleaseListEnvelope envelope = this._btx.GetSpClientReleaseManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{crRecno}")]
        public SpClientRelease GetClientRelease(int crRecno)
        {
            return this._btx.GetSpClientReleaseManager().Get(crRecno);
        }
        /*
       
        [HttpGet("GetDetailByCtCuRecno/{ctCurecno}")]
        public List<SpContact> GetDetailByCtCuRecno(int ctCurecno)
        {
            return this._btx.GetSpContactsManager().GetDetailByCtCuRecno(ctCurecno);
        }

        */
        [HttpPost]
        [Route("Create/")]
        public SpClientRelease SaveClientRelease([FromBody] SpClientRelease spClientRelease)
        {
            this._btx.GetSpClientReleaseManager().Create(spClientRelease);
            return spClientRelease;
        }
        [HttpPost]
        [Route("Update/")]
        public SpClientRelease UpdateClientRelease([FromBody] SpClientRelease cargo)
        {
            this._btx.GetSpClientReleaseManager().Update(cargo);
            return cargo;
        }

        [HttpGet("Client/list")]
        public ClientListEnvelope ReasonList()
        {
            ClientListEnvelope envelope = this._btx.GetClientManager().GetDropdownList();
            return envelope;
        }
        [HttpGet("MRelease/list")]
        public MajorReleaseListEnvelope ReasonMReleaseList()
        {
            MajorReleaseListEnvelope envelope = this._btx.GetMajorReleaseManager().GetDropdownList();
            return envelope;
        }
        [HttpGet("Staff/list")]
        public StaffListEnvelope ReasonStaffList()
        {
            StaffListEnvelope envelope = this._btx.GetSpStaffManager().GetDropdownList();
            return envelope;
        }
        [HttpPost]
        [Route("Delete/{crRecno}")]
        public void deleteStaff(int crRecno)
        {
            this._btx.GetSpClientReleaseManager().Delete(crRecno);
        }
        [HttpGet("ClientListByReleaseNo")]
        public ClientReleaseListEnvelope ClientListByReleaseNo([FromQuery] ClientReleaseListHelper listHelper)
        {
            ClientReleaseListEnvelope envelope = this._btx.GetClientManager().ClientListByReleaseNo(listHelper);
            return envelope;
        }
        [HttpPost]
        [Route("updateSchedule/")]
        public SpClientRelease updateSchedule([FromBody] SpClientRelease spClientRelease)
        {
            this._btx.GetSpClientReleaseManager().updateSchedule(spClientRelease);
            return spClientRelease;
        }
        [HttpPost]
        [Route("markSent/")]
        public SpClientRelease markSent([FromBody] SpClientRelease spClientRelease)
        {
            this._btx.GetSpClientReleaseManager().markSent(spClientRelease);
            return spClientRelease;
        }
        [HttpPost]
        [Route("markApplied/")]
        public SpClientRelease markApplied([FromBody] SpClientRelease spClientRelease)
        {
            this._btx.GetSpClientReleaseManager().markApplied(spClientRelease);
            return spClientRelease;
        }
        [HttpPost]
        [Route("saveClientReleases/")]
        public SpClientRelease saveClientReleases([FromBody] SpClientRelease spClientRelease)
        {
            this._btx.GetSpClientReleaseManager().saveClientReleases(spClientRelease);
            return spClientRelease;
        }
    }
}

