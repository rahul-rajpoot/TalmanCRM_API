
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
        public ContractListEnvelope ContractList([FromQuery] ContractListHelper listHelper)
        {
            ContractListEnvelope envelope = this._btx.GetContractManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [Route("Create/")]
        public SpContract SaveContract([FromBody] SpContract spContract)
        {
            this._btx.GetContractManager().Create(spContract);
            return spContract;
        }
        [HttpPost]
        [Route("Update/")]
        public SpContract UpdateContract([FromBody] SpContract spContract)
        {
            this._btx.GetContractManager().Update(spContract);
            return spContract;
        }
        [HttpGet("GetDetailByCoCuRecno/{coCurecno}")]
        public List<SpContract> GetDetailByCoCuRecno(int coCurecno)
        {
            return this._btx.GetContractManager().GetDetailByCoCuRecno(coCurecno);
        }

        [Route("addNewDbCount/")]
        public SpContract addNewDbCount([FromBody] SpContract spContract)
        {
            this._btx.GetContractManager().addNewDbCount(spContract);
            return spContract;
        }

        [Route("updateContractForm/")]
        public SpContract updateContractForm([FromBody] SpContract spContract)
        {
            this._btx.GetContractManager().updateContractForm(spContract);
            return spContract;
        }


        [HttpPost]
        [Route("changeStatusInActive/{coRecno}")]
        public void changeStatusInActive(int coRecno)
        {
            this._btx.GetContractManager().changeStatusInActive(coRecno);
        }
    }
}

