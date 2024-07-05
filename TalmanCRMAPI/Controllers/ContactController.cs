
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
            ContactListEnvelope envelope = this._btx.GetSpContectsManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{CtRecno}")]
        public SpContact GetPortVisit(int CtRecno)
        {
            return this._btx.GetSpContectsManager().Get(CtRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpContact SaveCargo([FromBody] SpContact spContact)
        {
            this._btx.GetSpContectsManager().Create(spContact);
            return spContact;
        }
        [HttpPost]
        [Route("Update/")]
        public SpContact UpdateContact([FromBody] SpContact cargo)
        {
            this._btx.GetSpContectsManager().Update(cargo);
            return cargo;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
    }
}

