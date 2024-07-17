
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Contract/")]
    [ApiController]
    public class ContractController : RootApiController
    {
        [HttpGet("list")]
        public ContractListEnvelope LocationsList([FromQuery] ContractListHelper listHelper)
        {
            ContractListEnvelope envelope = this._btx.GetContractManager().GetListEnvelope(listHelper);
            return envelope;
        }
        //[HttpGet("{CtRecno}")]
        //public SpContact GetPortVisit(int CtRecno)
        //{
        //    return this._btx.GetSpContactsManager().Get(CtRecno);
        //}
        //[HttpPost]
        //[Route("Create/")]
        //public SpContact SaveCargo([FromBody] SpContact spContact)
        //{
        //    this._btx.GetSpContactsManager().Create(spContact);
        //    return spContact;
        //}
        //[HttpPost]
        //[Route("Update/")]
        //public SpContact UpdateContact([FromBody] SpContact cargo)
        //{
        //    this._btx.GetSpContactsManager().Update(cargo);
        //    return cargo;
        //}

        [HttpGet("GetDetailByCtCuRecno/{ctCurecno}")]
        public List<SpContract> GetDetailByCtCuRecno(int ctCurecno)
        {
            return this._btx.GetContractManager().GetDetailByCtCuRecno(ctCurecno);
        }

        //[HttpPost]
        //[Route("delete/{ctRecno}")]
        //public void delete(int ctRecno)
        //{
        //    this._btx.GetSpContactsManager().Delete(ctRecno);
        //}
        //[HttpGet("Client/list")]
        //public ClientListEnvelope ReasonList()
        //{
        //    ClientListEnvelope envelope = this._btx.GetClientManager().GetDropdownList();
        //    return envelope;
        //}

    }
}

