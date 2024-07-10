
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
        /*[HttpGet("{CtRecno}")]
        public SpContact GetPortVisit(int CtRecno)
        {
            return this._btx.GetSpContactsManager().Get(CtRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpContact SaveCargo([FromBody] SpContact spContact)
        {
            this._btx.GetSpContactsManager().Create(spContact);
            return spContact;
        }
        [HttpPost]
        [Route("Update/")]
        public SpContact UpdateContact([FromBody] SpContact cargo)
        {
            this._btx.GetSpContactsManager().Update(cargo);
            return cargo;
        }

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
        [HttpGet("Client/list")]
        public ClientListEnvelope ReasonList()
        {
            ClientListEnvelope envelope = this._btx.GetClientManager().GetDropdownList();
            return envelope;
        }
*/
    }
}

