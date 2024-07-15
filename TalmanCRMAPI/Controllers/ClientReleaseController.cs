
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

        [HttpPost]
        [Route("delete/{ctRecno}")]
        public void delete(int ctRecno)
        {
            this._btx.GetSpContactsManager().Delete(ctRecno);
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

    }
}

