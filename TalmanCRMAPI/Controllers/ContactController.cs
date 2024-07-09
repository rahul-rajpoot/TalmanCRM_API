
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Contact/")]
    [ApiController]
    public class ContactController : RootApiController
    {                
        [HttpGet("list")]
        public ContactListEnvelope LocationsList([FromQuery] ContactListHelper listHelper)
        {
            ContactListEnvelope envelope = this._btx.GetSpContactsManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{CtRecno}")]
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

        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
        [HttpGet("Client/list")]
        public ClientListEnvelope ReasonList()
        {
            ClientListEnvelope envelope = this._btx.GetSpContactsManager().GetDropdownList();
            return envelope;
        }

    }
}

