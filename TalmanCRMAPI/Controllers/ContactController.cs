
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
        public ContactListEnvelope ContactList([FromQuery] ContactListHelper listHelper)
        {
            ContactListEnvelope envelope = this._btx.GetSpContactsManager().GetListEnvelope(listHelper);
            return envelope;
        }

        [HttpGet("{CtRecno}")]
        public SpContact GetContact(int CtRecno)
        {
            return this._btx.GetSpContactsManager().Get(CtRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpContact ContactCargo([FromBody] SpContact spContact)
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
        [HttpGet("listByClientRecNo/{cuRecno}")]
        public List<SpContact> listByClientRecNo(int cuRecno)
        {
            List<SpContact> list = this._btx.GetSpContactsManager().GetDetailByCtCuRecno(cuRecno);
            return list;
        }
        [HttpGet("All/list")]
        public ContactListEnvelope ClientList()
        {
            ContactListEnvelope envelope = this._btx.GetSpContactsManager().GetAllDropdownList();
            return envelope;
        }
        [HttpPost]
        [Route("ChangeStatus/{CtRecno}/{Status}")]
        public void ChangeStatus(int ctRecno, bool status)
        {
            this._btx.GetSpContactsManager().ChangeStatus(ctRecno, status);
        }
        [HttpPost]
        [Route("DetailConfirm/{CtRecno}")]
        public void DetailConfirm(int ctRecno)
        {
            this._btx.GetSpContactsManager().DetailConfirm(ctRecno);
        }
    }
}

