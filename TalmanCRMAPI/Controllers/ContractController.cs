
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
        [Route("Create/")]
        public SpContract SaveClientVisit([FromBody] SpContract spContract)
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

        [Route("addNewContract/")]
        public SpContract addNewContract([FromBody] SpContract spContract)
        {
            this._btx.GetContractManager().addNewContract(spContract);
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

